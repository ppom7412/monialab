namespace Monialab.Game
{
    public enum ActorStateId
    {
        /// <summary>다음 행동을 정한다.</summary>
        Idle,
        /// <summary>배정된 방에서 작업한다.</summary>
        Working,
        /// <summary>문으로 다른 방에 이동한다.</summary>
        Moving,
        /// <summary>작업 방이 꽉 차 있어 차례를 기다린다.</summary>
        Waiting,
        /// <summary>휴게실에서 정신을 회복한다.</summary>
        Resting,
        /// <summary>회복실에서 체력을 회복한다.</summary>
        Recovering,
    }
}
