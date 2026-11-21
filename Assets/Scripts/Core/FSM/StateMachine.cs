using System;
using System.Collections.Generic;

namespace Monialab.Core
{
    /// <summary>
    /// enum ID로 상태를 구분하는 유한 상태 머신.
    /// Tick 안에서 ChangeState를 호출해도 된다(현재 상태 Exit → 새 상태 Enter가 즉시 실행된다).
    /// </summary>
    public sealed class StateMachine<TStateId> where TStateId : struct, Enum
    {
        private readonly Dictionary<TStateId, IState> _states = new Dictionary<TStateId, IState>();

        public TStateId CurrentId { get; private set; }
        public IState Current { get; private set; }
        public bool IsRunning => Current != null;

        /// <summary>(이전 상태, 새 상태)</summary>
        public event Action<TStateId, TStateId> StateChanged;

        public void Register(TStateId id, IState state)
        {
            _states[id] = state ?? throw new ArgumentNullException(nameof(state));
        }

        public void Start(TStateId initial)
        {
            Current = Get(initial);
            CurrentId = initial;
            Current.Enter();
        }

        public void ChangeState(TStateId id)
        {
            IState next = Get(id);
            TStateId previousId = CurrentId;

            Current?.Exit();
            CurrentId = id;
            Current = next;
            Current.Enter();

            StateChanged?.Invoke(previousId, id);
        }

        public void Tick(float deltaTime)
        {
            Current?.Tick(deltaTime);
        }

        private IState Get(TStateId id)
        {
            if (!_states.TryGetValue(id, out IState state))
            {
                throw new InvalidOperationException($"등록되지 않은 상태입니다: {id}");
            }
            return state;
        }
    }
}
