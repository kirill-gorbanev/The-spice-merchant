using System;
using UnityEngine;

namespace Code.Roguelike.PrimitiveInventory
{
    [Serializable]
    public class ChunkCode : IChunkStats
    {
        [field: SerializeField] public string Code { get; set; }
    }

    public class TargetResource : ITargetResource
    {
        private string _code;

        public override string Code => _code;
        public override Vector2Int CodePos { get; set; }

        public override ITargetResource Init(string code)
        {
            _code = code;
            return this;
        }

        public override string Puck()
        {
            return Code;
        }
    }
}