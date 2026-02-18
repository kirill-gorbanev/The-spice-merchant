using System;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Code.Roguelike
{
    [Serializable]
    public class SpawnRule
    {
        [SerializeField] public IChunkStats prefab;
        public float minNoise;
        public float maxNoise;
    }

    [CreateAssetMenu(fileName = "ChunkConfig", menuName = "ChunkConfig")]
    public class ChunkConfig : SerializedScriptableObject
    {
        [SerializeField] private AnimationCurve distributionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [field: SerializeField] private IChunkStats[] prefabs;

        [SerializeField] private SpawnRule[] spawnRules;


        private void OnValidate()
        {
            GenerateSpawnRules();
        }

        private void GenerateSpawnRules()
        {
            int count = prefabs.Length;
            spawnRules = new SpawnRule[count];

            for (int i = 0; i < count; i++)
            {
                if (prefabs[i] is ChunkStat s)
                    s.Code = i.ToString();
                spawnRules[i] = new SpawnRule
                {
                    prefab = prefabs[i],
                    minNoise = distributionCurve.Evaluate((float)i / count),
                    maxNoise = distributionCurve.Evaluate((float)(i + 1) / count)
                };
            }
        }

        public IChunkStats GetPrefabForNoise(float noiseValue)
            => spawnRules.SingleOrDefault(x => noiseValue >= x.minNoise && noiseValue <= x.maxNoise)?.prefab ??
               spawnRules[0].prefab;
    }
}