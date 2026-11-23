using System.Collections.Generic;

namespace Monialab.Game
{
    /// <summary>
    /// 일꾼의 행동 대기열.
    /// - 실행 중인 행동(Current)은 하나이고, 나머지는 우선순위가 높은 순(같으면 들어온 순)으로 기다린다(Waiting).
    /// - 실행 중인 행동은 더 급한 행동이 들어와도 계속된다. 끝나야 다음 행동으로 넘어간다.
    /// - 중단(InterruptAction)이 들어오면 실행 중인 행동을 멈춰 대기열로 돌려보내고, 그 시점에 가장 급한 행동을 실행한다.
    ///   돌려보낸 행동은 같은 우선순위 중 맨 앞에 서서 나중에 이어서 한다.
    /// </summary>
    public sealed class ActorActionQueue
    {
        private readonly List<ActorAction> _waiting = new List<ActorAction>();
        private ActorAction _current;

        /// <summary>지금 실행 중인 행동. 없으면 null.</summary>
        public ActorAction Current => _current;
        /// <summary>기다리는 행동들(실행 순서대로)</summary>
        public IReadOnlyList<ActorAction> Waiting => _waiting;

        /// <summary>
        /// 행동을 대기열에 넣는다. priority를 주면 그 값으로, 없으면 행동의 DefaultPriority로 자리가 정해진다.
        /// 중단(InterruptAction)은 항상 맨 앞이어야 하므로 지정한 값을 무시하고, 다른 행동은 중단보다 높아질 수 없다.
        /// </summary>
        public void Enqueue(ActorAction action, int? priority = null)
        {
            if (action == null || action == _current || _waiting.Contains(action)) return;

            int value = action is InterruptAction
                ? ActorAction.PriorityInterrupt
                : System.Math.Min(priority ?? action.DefaultPriority, ActorAction.PriorityInterrupt - 1);
            action.AssignPriority(value);

            Insert(action, aheadOfSamePriority: false);
        }

        /// <summary>실행 중이면 멈추고, 기다리는 중이면 대기열에서 뺀다.</summary>
        public void Cancel(Actor actor, ActorAction action)
        {
            if (action == null) return;

            if (action == _current)
            {
                _current = null;
                action.Stop(actor);
                return;
            }
            _waiting.Remove(action);
        }

        public void Clear(Actor actor)
        {
            _current?.Stop(actor);
            _current = null;
            _waiting.Clear();
        }

        /// <summary>실행 중이거나 기다리는 행동 중에 T가 있는지</summary>
        public bool Contains<T>() where T : ActorAction
        {
            if (_current is T) return true;
            foreach (ActorAction action in _waiting)
            {
                if (action is T) return true;
            }
            return false;
        }

        public void Tick(Actor actor, float deltaTime)
        {
            // 중단은 우선순위가 가장 높아 항상 맨 앞에 있다. 여러 개가 쌓여 있어도 한 번에 처리한다.
            bool interruptRequested = false;
            while (_waiting.Count > 0 && _waiting[0] is InterruptAction interrupt)
            {
                _waiting.RemoveAt(0);
                interrupt.Start(actor);
                interrupt.Tick(actor, deltaTime);
                interrupt.Stop(actor);
                interruptRequested = true;
            }

            if (interruptRequested)
            {
                if (_current != null)
                {
                    ActorAction interrupted = _current;
                    _current = null;
                    interrupted.Stop(actor);
                    Insert(interrupted, aheadOfSamePriority: true);
                }
            }

            if (_current == null && _waiting.Count > 0)
            {
                _current = _waiting[0];
                _waiting.RemoveAt(0);
                _current.Start(actor);
            }

            if (_current == null) return;

            ActorActionStatus status = _current.Tick(actor, deltaTime);
            if (status != ActorActionStatus.Running)
            {
                ActorAction finished = _current;
                _current = null;
                finished.Stop(actor);
            }
        }

        private void Insert(ActorAction action, bool aheadOfSamePriority)
        {
            int insertAt = _waiting.Count;
            for (int i = 0; i < _waiting.Count; i++)
            {
                int other = _waiting[i].Priority;
                if (action.Priority > other || (aheadOfSamePriority && action.Priority == other))
                {
                    insertAt = i;
                    break;
                }
            }
            _waiting.Insert(insertAt, action);
        }
    }
}
