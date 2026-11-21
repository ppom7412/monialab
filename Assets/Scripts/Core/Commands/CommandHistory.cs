using System.Collections.Generic;

namespace Monialab.Core
{
    public enum CommandAction
    {
        Execute,
        Undo,
        Redo,
    }

    /// <summary>커맨드가 실행/취소/재실행될 때 발행된다. 로그 기록과 UI 갱신에 쓴다.</summary>
    public readonly struct CommandExecutedEvent : IGameEvent
    {
        public readonly ICommand Command;
        public readonly CommandAction Action;

        public CommandExecutedEvent(ICommand command, CommandAction action)
        {
            Command = command;
            Action = action;
        }
    }

    /// <summary>
    /// 커맨드를 실행하고 Undo/Redo 기록을 관리한다.
    /// 새 커맨드를 실행하면 Redo 기록은 지워진다. 기록 개수가 capacity를 넘으면 가장 오래된 것부터 버린다.
    /// </summary>
    public sealed class CommandHistory
    {
        private readonly int _capacity;
        private readonly List<ICommand> _undo = new List<ICommand>();
        private readonly Stack<ICommand> _redo = new Stack<ICommand>();

        public CommandHistory(int capacity = 100)
        {
            _capacity = capacity < 1 ? 1 : capacity;
        }

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;
        public int UndoCount => _undo.Count;
        public int RedoCount => _redo.Count;

        public bool Execute(ICommand command)
        {
            if (command == null || !command.Execute()) return false;

            PushUndo(command);
            _redo.Clear();
            EventBus<CommandExecutedEvent>.Publish(new CommandExecutedEvent(command, CommandAction.Execute));
            return true;
        }

        public bool Undo()
        {
            if (_undo.Count == 0) return false;

            ICommand command = _undo[_undo.Count - 1];
            _undo.RemoveAt(_undo.Count - 1);
            command.Undo();
            _redo.Push(command);
            EventBus<CommandExecutedEvent>.Publish(new CommandExecutedEvent(command, CommandAction.Undo));
            return true;
        }

        public bool Redo()
        {
            if (_redo.Count == 0) return false;

            ICommand command = _redo.Pop();
            if (!command.Execute())
            {
                // 그사이 상태가 바뀌어 다시 실행할 수 없다. 남은 Redo 기록도 의미가 없으므로 비운다.
                _redo.Clear();
                return false;
            }

            PushUndo(command);
            EventBus<CommandExecutedEvent>.Publish(new CommandExecutedEvent(command, CommandAction.Redo));
            return true;
        }

        public void Clear()
        {
            _undo.Clear();
            _redo.Clear();
        }

        private void PushUndo(ICommand command)
        {
            _undo.Add(command);
            if (_undo.Count > _capacity)
            {
                _undo.RemoveAt(0);
            }
        }
    }
}
