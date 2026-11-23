using Monialab.Core;

namespace Monialab.Game
{
    /// <summary>
    /// 유저가 일꾼에게 행동을 직접 지시한다(우선순위 지정 가능). Undo하면 그 행동을 대기열에서 뺀다(실행 중이면 멈춘다).
    /// 사용: GameManager.Instance.ExecuteCommand(new EnqueueActionCommand(actor, action, priority));
    /// </summary>
    public sealed class EnqueueActionCommand : ICommand
    {
        private readonly Actor _actor;
        private readonly ActorAction _action;
        private readonly int? _priority;

        /// <param name="priority">대기열 우선순위. null이면 행동의 기본 우선순위.</param>
        public EnqueueActionCommand(Actor actor, ActorAction action, int? priority = null)
        {
            _actor = actor;
            _action = action;
            _priority = priority;
        }

        public string Description =>
            $"행동 지시: {(_actor != null ? _actor.ActorName : "?")} → {_action?.Name ?? "?"}" +
            (_priority.HasValue ? $" (우선순위 {_priority.Value})" : string.Empty);

        public bool Execute()
        {
            if (_actor == null || _action == null) return false;
            _actor.EnqueueAction(_action, _priority);
            return true;
        }

        public void Undo()
        {
            if (_actor != null) _actor.CancelAction(_action);
        }
    }
}
