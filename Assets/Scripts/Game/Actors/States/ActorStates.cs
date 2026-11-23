using Monialab.Core;

namespace Monialab.Game
{
    // 일꾼 FSM 상태들. 지금은 틀만 있고 동작은 비어 있다.
    // 상태별 동작이 정해지면 해당 클래스의 Enter / Tick / Exit를 채운다.

    internal abstract class ActorState : IState
    {
        protected readonly Actor Actor;

        protected ActorState(Actor actor)
        {
            Actor = actor;
        }

        public virtual void Enter() { }
        public virtual void Tick(float deltaTime) { }
        public virtual void Exit() { }
    }

    internal sealed class IdleState : ActorState
    {
        public IdleState(Actor actor) : base(actor) { }
    }

    internal sealed class WorkingState : ActorState
    {
        public WorkingState(Actor actor) : base(actor) { }
    }

    internal sealed class MovingState : ActorState
    {
        public MovingState(Actor actor) : base(actor) { }
    }

    internal sealed class WaitingState : ActorState
    {
        public WaitingState(Actor actor) : base(actor) { }
    }

    internal sealed class RestingState : ActorState
    {
        public RestingState(Actor actor) : base(actor) { }
    }

    internal sealed class RecoveringState : ActorState
    {
        public RecoveringState(Actor actor) : base(actor) { }
    }
}
