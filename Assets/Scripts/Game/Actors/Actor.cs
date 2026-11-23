using Monialab.Core;
using UnityEngine;

namespace Monialab.Game
{
    /// <summary>
    /// 일꾼. 레벨, 이름, 커스터마이징 정보, 조사 능력치, 체력·정신을 가진다.
    ///
    /// 자율 행동(심즈 방식):
    ///   1. 할 일은 행동(ActorAction)으로 대기열에 쌓인다(EnqueueAction).
    ///   2. 실행 중인 행동은 끝날 때까지 계속한다. 바꾸려면 중단(Interrupt)을 넣어야 한다.
    ///   3. 매 프레임 컨디션을 확인해서, 체력·정신이 기준 아래면 회복/휴식 행동을 급한 우선순위로 넣고 중단도 함께 넣는다.
    ///   4. 실행 중인 행동의 State가 FSM 상태가 된다. 할 일이 없으면 Idle.
    /// 상태가 바뀌면 ActorStateChangedEvent를 발행한다.
    /// </summary>
    public class Actor : MonoBehaviour
    {
        [SerializeField] private string _actorName;
        [SerializeField, Min(1)] private int _level = 1;
        [SerializeField] private ResearchStats _researchStats;
        [SerializeField] private ActorVitals _vitals = new ActorVitals();
        [SerializeField] private ActorCustomization _customization = new ActorCustomization();

        [Header("자율 행동")]
        [Tooltip("체력이 최대치의 이 비율 이하면 체력 회복을 급한 행동으로 넣는다.")]
        [SerializeField, Range(0f, 1f)] private float _urgentHpRatio = 0.3f;
        [Tooltip("정신이 최대치의 이 비율 이하면 휴식을 급한 행동으로 넣는다.")]
        [SerializeField, Range(0f, 1f)] private float _urgentMentalRatio = 0.3f;
        [SerializeField, Min(0f)] private float _recoverHpPerSecond = 10f;
        [SerializeField, Min(0f)] private float _restMentalPerSecond = 10f;

        private StateMachine<ActorStateId> _fsm;
        private readonly ActorActionQueue _actions = new ActorActionQueue();

        public string ActorName => _actorName;
        public int Level => _level;
        public ResearchStats ResearchStats => _researchStats;
        public ActorVitals Vitals => _vitals;
        public ActorCustomization Customization => _customization;
        public ActorStateId State => _fsm != null ? _fsm.CurrentId : ActorStateId.Idle;
        public ActorActionQueue Actions => _actions;

        private void Awake()
        {
            _fsm = new StateMachine<ActorStateId>();
            _fsm.Register(ActorStateId.Idle, new IdleState(this));
            _fsm.Register(ActorStateId.Working, new WorkingState(this));
            _fsm.Register(ActorStateId.Moving, new MovingState(this));
            _fsm.Register(ActorStateId.Waiting, new WaitingState(this));
            _fsm.Register(ActorStateId.Resting, new RestingState(this));
            _fsm.Register(ActorStateId.Recovering, new RecoveringState(this));
            _fsm.StateChanged += OnStateChanged;
        }

        private void Start()
        {
            _fsm.Start(ActorStateId.Idle);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            QueueUrgentActions();
            _actions.Tick(this, deltaTime);
            SyncState();
            _fsm.Tick(deltaTime);
        }

        /// <summary>
        /// 할 일을 대기열에 넣는다. priority를 주면 그 값으로, 없으면 행동의 기본 우선순위로 자리가 정해진다.
        /// 유저 조작으로 넣을 때는 EnqueueActionCommand를 쓴다(Undo 지원).
        /// </summary>
        public void EnqueueAction(ActorAction action, int? priority = null) => _actions.Enqueue(action, priority);

        public void CancelAction(ActorAction action) => _actions.Cancel(this, action);

        public void TakeDamage(DamageType type, float amount) => _vitals.TakeDamage(type, amount);

        /// <summary>개체를 조사하며 받는 데미지(체력·정신)를 한 번 적용한다.</summary>
        public void TakeResearchDamage(ResearchStats subjectStats)
        {
            TakeDamage(DamageType.Health, ResearchDamageFormula.HealthDamage(_researchStats, subjectStats));
            TakeDamage(DamageType.Mental, ResearchDamageFormula.MentalDamage(_researchStats, subjectStats));
        }

        /// <summary>실행 중인 행동을 멈추고 대기열에서 가장 급한 행동으로 넘어가게 한다(중단 행동을 넣는다).</summary>
        public void Interrupt()
        {
            if (!_actions.Contains<InterruptAction>())
            {
                _actions.Enqueue(new InterruptAction());
            }
        }

        /// <summary>
        /// 컨디션이 나쁘면 회복/휴식을 급한 행동으로 넣는다(이미 있으면 다시 넣지 않는다).
        /// 실행 중인 행동보다 급하면 중단도 함께 넣어서 바로 바꾼다.
        /// </summary>
        private void QueueUrgentActions()
        {
            if (_vitals.Hp <= _vitals.MaxHp * _urgentHpRatio && !_actions.Contains<RecoverAction>())
            {
                QueueUrgent(new RecoverAction(_recoverHpPerSecond));
            }

            if (_vitals.Mental <= _vitals.MaxMental * _urgentMentalRatio && !_actions.Contains<RestAction>())
            {
                QueueUrgent(new RestAction(_restMentalPerSecond));
            }
        }

        private void QueueUrgent(ActorAction action)
        {
            _actions.Enqueue(action);
            if (_actions.Current != null && action.Priority > _actions.Current.Priority)
            {
                Interrupt();
            }
        }

        /// <summary>실행 중인 행동의 상태로 FSM을 맞춘다.</summary>
        private void SyncState()
        {
            ActorStateId target = _actions.Current != null ? _actions.Current.State : ActorStateId.Idle;
            if (target != _fsm.CurrentId)
            {
                _fsm.ChangeState(target);
            }
        }

        private void OnStateChanged(ActorStateId previous, ActorStateId current)
        {
            EventBus<ActorStateChangedEvent>.Publish(new ActorStateChangedEvent(this, previous, current));
        }
    }
}
