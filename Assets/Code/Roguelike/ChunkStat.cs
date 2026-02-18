using UnityEngine;

namespace Code.Roguelike
{
    public interface IChunkStats
    {
        public string Code { get; set; }
    }

    public class ChunkStat : MonoBehaviour, IChunkStats
    {
        [field: SerializeField] public string Code { get; set; }
    }
}