using System;
using System.Collections.Generic;
using UnityEngine;

namespace Monialab.Game
{
    /// <summary>파츠 하나(헤어, 의상, 액세서리 등)와 유저가 지정한 색상.</summary>
    [Serializable]
    public struct ActorPart
    {
        [SerializeField] private string _partId;
        [Tooltip("#RRGGBB 형식")]
        [SerializeField] private string _colorHex;

        public ActorPart(string partId, string colorHex)
        {
            _partId = partId;
            _colorHex = colorHex;
        }

        public string PartId => _partId;
        public string ColorHex => _colorHex;
    }

    /// <summary>일꾼의 외형 정보(파츠 ID와 색상 목록).</summary>
    [Serializable]
    public class ActorCustomization
    {
        [SerializeField] private List<ActorPart> _parts = new List<ActorPart>();

        public IReadOnlyList<ActorPart> Parts => _parts;
    }
}
