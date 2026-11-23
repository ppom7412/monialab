using System;
using UnityEngine;

namespace Monialab.Game
{
    /// <summary>일꾼의 체력과 정신. 데미지를 받으면 줄고, 값은 0 ~ 최대치 사이로 유지된다.</summary>
    [Serializable]
    public class ActorVitals
    {
        [SerializeField, Min(1f)] private float _maxHp = 100f;
        [SerializeField, Min(0f)] private float _hp = 100f;
        [SerializeField, Min(1f)] private float _maxMental = 100f;
        [SerializeField, Min(0f)] private float _mental = 100f;

        public float MaxHp => _maxHp;
        public float Hp => _hp;
        public float MaxMental => _maxMental;
        public float Mental => _mental;

        public void TakeDamage(DamageType type, float amount)
        {
            if (amount <= 0f) return;

            switch (type)
            {
                case DamageType.Health:
                    ChangeHp(-amount);
                    break;
                case DamageType.Mental:
                    ChangeMental(-amount);
                    break;
            }
        }

        public void ChangeHp(float amount) => _hp = Mathf.Clamp(_hp + amount, 0f, _maxHp);
        public void ChangeMental(float amount) => _mental = Mathf.Clamp(_mental + amount, 0f, _maxMental);
    }
}
