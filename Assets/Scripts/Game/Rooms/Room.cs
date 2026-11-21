using UnityEngine;

namespace Monialab.Game
{
    /// <summary>방 하나. 씬에 배치하면 RoomManager가 초기화 때 찾아 등록한다.</summary>
    public class Room : MonoBehaviour
    {
        [Tooltip("방을 찾는 고유 ID. 방마다 달라야 한다.")]
        [SerializeField] private string _roomId;
        [SerializeField] private RoomType _roomType = RoomType.Research;

        public string RoomId => _roomId;
        public RoomType RoomType => _roomType;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(_roomId))
            {
                _roomId = name;
            }
        }
    }
}
