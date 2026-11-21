using Monialab.Core;

namespace Monialab.Game
{
    // 게임 전역 이벤트 모음. 새 이벤트는 readonly struct + IGameEvent로 여기에 추가한다.

    /// <summary>GameManager의 초기화가 끝났을 때</summary>
    public readonly struct GameReadyEvent : IGameEvent { }
}
