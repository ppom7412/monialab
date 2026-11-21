using System;
using System.Collections.Generic;
using UnityEngine;

namespace Monialab.Core
{
    /// <summary>EventBus로 주고받는 이벤트 표시용 인터페이스. 이벤트는 struct로 만든다.</summary>
    public interface IGameEvent { }

    /// <summary>
    /// 타입별 전역 이벤트 버스. 시스템끼리 직접 참조하지 않고 이벤트로 통신한다.
    /// <code>
    /// EventBus&lt;WorkPerformedEvent&gt;.Subscribe(OnWork);   // OnEnable
    /// EventBus&lt;WorkPerformedEvent&gt;.Unsubscribe(OnWork); // OnDisable
    /// EventBus&lt;WorkPerformedEvent&gt;.Publish(new WorkPerformedEvent(...));
    /// </code>
    /// 구독한 쪽은 반드시 해제해야 한다(파괴된 오브젝트의 핸들러가 남으면 예외가 난다).
    /// </summary>
    public static class EventBus<T> where T : struct, IGameEvent
    {
        private static readonly List<Action<T>> Handlers = new List<Action<T>>();
        private static Action<T>[] _snapshot = Array.Empty<Action<T>>();
        private static bool _dirty;

        static EventBus()
        {
            EventBusRegistry.Register(Clear);
        }

        public static int SubscriberCount => Handlers.Count;

        public static void Subscribe(Action<T> handler)
        {
            if (handler == null || Handlers.Contains(handler)) return;
            Handlers.Add(handler);
            _dirty = true;
        }

        public static void Unsubscribe(Action<T> handler)
        {
            if (handler != null && Handlers.Remove(handler))
            {
                _dirty = true;
            }
        }

        /// <summary>
        /// 구독자에게 이벤트를 보낸다. 발행 중에 구독/해제해도 안전하다(다음 발행부터 반영).
        /// 한 구독자의 예외는 로그만 남기고 나머지 구독자에게 계속 전달한다.
        /// </summary>
        public static void Publish(T evt)
        {
            if (_dirty)
            {
                _snapshot = Handlers.ToArray();
                _dirty = false;
            }

            Action<T>[] handlers = _snapshot;
            for (int i = 0; i < handlers.Length; i++)
            {
                try
                {
                    handlers[i](evt);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }

        public static void Clear()
        {
            Handlers.Clear();
            _snapshot = Array.Empty<Action<T>>();
            _dirty = false;
        }
    }

    /// <summary>
    /// 플레이 모드 진입 시 모든 EventBus를 비운다.
    /// Enter Play Mode Options로 도메인 리로드를 끈 경우에도 이전 플레이의 구독자가 남지 않게 한다.
    /// </summary>
    internal static class EventBusRegistry
    {
        private static readonly List<Action> Clearers = new List<Action>();

        public static void Register(Action clear) => Clearers.Add(clear);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearAll()
        {
            for (int i = 0; i < Clearers.Count; i++)
            {
                Clearers[i]();
            }
        }
    }
}
