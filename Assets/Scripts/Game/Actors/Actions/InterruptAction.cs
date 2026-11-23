namespace Monialab.Game
{
    /// <summary>
    /// 중단. 실행 중인 행동은 다른 행동이 더 급해도 그대로 계속되고, 이 행동이 들어와야만 멈춘다.
    /// 대기열이 처리하면 실행 중이던 행동을 멈춰 대기열로 돌려보내고(나중에 이어서 함),
    /// 다음으로 급한 행동이 실행되게 한다. 그 자체는 즉시 끝난다.
    /// </summary>
    public sealed class InterruptAction : ActorAction
    {
        public override string Name => "중단";
        public override ActorStateId State => ActorStateId.Idle;
        public override int DefaultPriority => PriorityInterrupt;

        public override ActorActionStatus Tick(Actor actor, float deltaTime) => ActorActionStatus.Completed;
    }
}
