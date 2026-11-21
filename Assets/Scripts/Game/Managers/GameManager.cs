using Monialab.Core;
using UnityEngine;

namespace Monialab.Game
{
    /// <summary>
    /// 게임 진입점. 매니저 초기화 순서와 커맨드 실행을 맡는다.
    /// 씬의 "Systems" 오브젝트에 GameManager와 RoomManager를 붙인다.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoSingleton<GameManager>
    {
        public CommandHistory Commands { get; } = new CommandHistory(100);
        public bool IsReady { get; private set; }

        private void Start()
        {
            if (!RoomManager.HasInstance)
            {
                Debug.LogError("[GameManager] 씬에 RoomManager가 없습니다.", this);
                return;
            }

            RoomManager.Instance.Initialize();

            IsReady = true;
            EventBus<GameReadyEvent>.Publish(new GameReadyEvent());
        }

        /// <summary>유저 조작은 이 메서드로 실행한다(Undo/Redo 기록, CommandExecutedEvent 발행).</summary>
        public bool ExecuteCommand(ICommand command) => Commands.Execute(command);
    }
}
