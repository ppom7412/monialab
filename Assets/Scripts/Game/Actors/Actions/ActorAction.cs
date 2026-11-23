namespace Monialab.Game
{
    public enum ActorActionStatus
    {
        /// <summary>계속 진행 중</summary>
        Running,
        /// <summary>목표를 이뤄 끝남</summary>
        Completed,
        /// <summary>할 수 없어서 끝남</summary>
        Failed,
    }

    /// <summary>
    /// 일꾼이 할 일 하나(심즈의 "행동 대기열" 항목). 대기열(ActorActionQueue)에 쌓이고,
    /// 실행 중인 행동이 끝나면 우선순위가 가장 높은 것부터 실행된다. 실행 중에는 State가 일꾼의 FSM 상태가 된다.
    /// 실행 중인 행동은 중단(InterruptAction)이 들어와야만 멈추고(Stop), 다시 차례가 오면 Start부터 다시 불린다.
    /// </summary>
    public abstract class ActorAction
    {
        /// <summary>평소 행동(작업 등)</summary>
        public const int PriorityNormal = 0;
        /// <summary>컨디션이 나빠서 자동으로 앞에 서는 행동(회복, 휴식)</summary>
        public const int PriorityUrgent = 100;
        /// <summary>중단(InterruptAction). 항상 대기열 맨 앞에 선다.</summary>
        public const int PriorityInterrupt = int.MaxValue;

        /// <summary>UI·로그 표시용 이름</summary>
        public abstract string Name { get; }

        /// <summary>이 행동을 하는 동안의 FSM 상태</summary>
        public abstract ActorStateId State { get; }

        /// <summary>우선순위를 따로 지정하지 않고 대기열에 넣었을 때 쓰는 값</summary>
        public virtual int DefaultPriority => PriorityNormal;

        /// <summary>
        /// 대기열에서의 우선순위. 높을수록 먼저 실행되고, 같으면 먼저 들어온 순서.
        /// 대기열에 넣을 때 정해진다(지정한 값, 없으면 DefaultPriority).
        /// </summary>
        public int Priority { get; private set; }

        internal void AssignPriority(int priority) => Priority = priority;

        /// <summary>실행을 시작(또는 중단 후 재개)할 때</summary>
        public virtual void Start(Actor actor) { }

        public abstract ActorActionStatus Tick(Actor actor, float deltaTime);

        /// <summary>끝났거나 중단(InterruptAction)으로 멈출 때</summary>
        public virtual void Stop(Actor actor) { }
    }
}
