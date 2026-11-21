using System.Collections.Generic;
using Monialab.Core;
using UnityEngine;

namespace Monialab.Game
{
    /// <summary>방 목록을 관리하고 ID로 방을 찾는다.</summary>
    public class RoomManager : MonoSingleton<RoomManager>
    {
        private readonly List<Room> _rooms = new List<Room>();
        private readonly Dictionary<string, Room> _roomsById = new Dictionary<string, Room>();

        public IReadOnlyList<Room> Rooms => _rooms;

        /// <summary>씬의 모든 방을 등록한다. GameManager가 호출한다.</summary>
        public void Initialize()
        {
            _rooms.Clear();
            _roomsById.Clear();
            foreach (Room room in FindObjectsByType<Room>())
            {
                Register(room);
            }
        }

        public void Register(Room room)
        {
            if (room == null || _rooms.Contains(room)) return;

            if (string.IsNullOrEmpty(room.RoomId) || _roomsById.ContainsKey(room.RoomId))
            {
                Debug.LogError($"[RoomManager] 방 ID가 비어 있거나 중복됩니다: '{room.RoomId}' ({room.name})", room);
                return;
            }

            _rooms.Add(room);
            _roomsById.Add(room.RoomId, room);
        }

        public void Unregister(Room room)
        {
            if (room != null && _rooms.Remove(room))
            {
                _roomsById.Remove(room.RoomId);
            }
        }

        public Room GetRoom(string roomId)
        {
            if (string.IsNullOrEmpty(roomId)) return null;
            _roomsById.TryGetValue(roomId, out Room room);
            return room;
        }
    }
}
