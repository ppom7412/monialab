using Monialab.Core;

namespace Monialab.Game
{
    // 게임 전역 이벤트 모음. 새 이벤트는 readonly struct + IGameEvent로 여기에 추가한다.

    /// <summary>GameManager의 초기화가 끝났을 때</summary>
    public readonly struct GameReadyEvent : IGameEvent { }

    /// <summary>일꾼의 FSM 상태가 바뀌었을 때</summary>
    public readonly struct ActorStateChangedEvent : IGameEvent
    {
        public readonly Actor Actor;
        public readonly ActorStateId Previous;
        public readonly ActorStateId Current;

        public ActorStateChangedEvent(Actor actor, ActorStateId previous, ActorStateId current)
        {
            Actor = actor;
            Previous = previous;
            Current = current;
        }
    }
}
