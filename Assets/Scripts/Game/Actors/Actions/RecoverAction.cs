namespace Monialab.Game
{
    /// <summary>
    /// 체력 회복. 체력이 나빠지면 일꾼이 자동으로 대기열 맨 앞에 넣는다. 체력이 가득 차면 끝난다.
    /// (회복실로 이동하는 부분은 방 이동이 생기면 붙인다. 지금은 제자리에서 회복한다.)
    /// </summary>
    public sealed class RecoverAction : ActorAction
    {
        private readonly float _hpPerSecond;

        public RecoverAction(float hpPerSecond)
        {
            _hpPerSecond = hpPerSecond;
        }

        public override string Name => "체력 회복";
        public override ActorStateId State => ActorStateId.Recovering;
        // 체력과 정신이 둘 다 나쁘면 체력부터
        public override int DefaultPriority => PriorityUrgent + 10;

        public override ActorActionStatus Tick(Actor actor, float deltaTime)
        {
            ActorVitals vitals = actor.Vitals;
            vitals.ChangeHp(_hpPerSecond * deltaTime);
            return vitals.Hp >= vitals.MaxHp ? ActorActionStatus.Completed : ActorActionStatus.Running;
        }
    }
}
