using UnityEngine;

namespace Monialab.Core
{
    /// <summary>
    /// 씬에 하나만 존재하는 MonoBehaviour 매니저의 베이스.
    /// 자동 생성하지 않는다. 씬(Systems 오브젝트)에 직접 배치하고, 초기화 순서는 GameManager가 정한다.
    /// 하위 클래스는 Awake 대신 OnSingletonAwake를 재정의한다.
    /// </summary>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        public static T Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"[{typeof(T).Name}] 중복 인스턴스를 제거합니다: {name}", this);
                // 같은 오브젝트에 다른 매니저가 붙어 있을 수 있으므로 컴포넌트만 제거한다.
                Destroy(this);
                return;
            }

            Instance = (T)this;
            OnSingletonAwake();
        }

        protected virtual void OnSingletonAwake() { }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
