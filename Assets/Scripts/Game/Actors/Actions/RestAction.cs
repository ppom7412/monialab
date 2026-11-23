namespace Monialab.Game
{
    /// <summary>
    /// 정신 회복(휴식). 정신이 나빠지면 일꾼이 자동으로 대기열 앞에 넣는다. 정신이 가득 차면 끝난다.
    /// (휴게실로 이동하는 부분은 방 이동이 생기면 붙인다. 지금은 제자리에서 쉰다.)
    /// </summary>
    public sealed class RestAction : ActorAction
    {
        private readonly float _mentalPerSecond;

        public RestAction(float mentalPerSecond)
        {
            _mentalPerSecond = mentalPerSecond;
        }

        public override string Name => "휴식";
        public override ActorStateId State => ActorStateId.Resting;
        public override int DefaultPriority => PriorityUrgent;

        public override ActorActionStatus Tick(Actor actor, float deltaTime)
        {
            ActorVitals vitals = actor.Vitals;
            vitals.ChangeMental(_mentalPerSecond * deltaTime);
            return vitals.Mental >= vitals.MaxMental ? ActorActionStatus.Completed : ActorActionStatus.Running;
        }
    }
}
