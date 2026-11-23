using System;
using UnityEngine;

namespace Monialab.Game
{
    /// <summary>
    /// 조사 능력치 4종. 일꾼(Actor)의 능력치와 조사 대상(생물)의 능력치를 비교해 결과물이 달라진다.
    /// 생물 쪽에서도 같은 타입을 쓸 수 있게 일꾼 전용 이름을 붙이지 않았다.
    /// </summary>
    [Serializable]
    public struct ResearchStats
    {
        [Tooltip("감각")]
        [SerializeField, Min(0)] private int _sense;
        [Tooltip("인지")]
        [SerializeField, Min(0)] private int _cognition;
        [Tooltip("지식")]
        [SerializeField, Min(0)] private int _knowledge;
        [Tooltip("교감")]
        [SerializeField, Min(0)] private int _empathy;

        public ResearchStats(int sense, int cognition, int knowledge, int empathy)
        {
            _sense = sense;
            _cognition = cognition;
            _knowledge = knowledge;
            _empathy = empathy;
        }

        /// <summary>감각</summary>
        public int Sense => _sense;
        /// <summary>인지</summary>
        public int Cognition => _cognition;
        /// <summary>지식</summary>
        public int Knowledge => _knowledge;
        /// <summary>교감</summary>
        public int Empathy => _empathy;
    }
}
