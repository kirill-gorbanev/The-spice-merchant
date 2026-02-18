using System;
using System.Collections.Generic;
using UniRx;
using Zenject;
using Object = UnityEngine.Object;

namespace Code.Roguelike
{
    public class SpawnChunk : IInitializable, IDisposable
    {
        [Inject] private readonly ChunkGenerateGrid _chunkGrid;
        [Inject] private readonly NoiseGenerate _noise;
        [Inject] private readonly PoolManager _poolManager;
        [Inject(Id = "Plane")] private readonly ChunkConfig _chunkConfig;

        private readonly CompositeDisposable _disposable = new();

        public void Initialize()
        {
            _chunkGrid.OnReloadCmd.Subscribe(_ => _poolManager.ReloadResources()).AddTo(_disposable);

            _chunkGrid.OnGenerateCmd.Subscribe(_ =>
            {
                foreach (var chunk in _chunkGrid.LoadChunks)
                { 
                    var range = _noise.GetCalcNoise(chunk);
                    if (_chunkConfig.GetPrefabForNoise(range) is not ChunkStat p)
                        continue;
                    var c = _poolManager.GetResource(p);
                    c.transform.position = new(chunk.x,  chunk.y);
                }
            }).AddTo(_disposable);
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }

    public class PoolManager
    {
        private readonly Dictionary<string, Queue<ChunkStat>> _pools = new();

        private readonly List<ChunkStat> _activeResources = new();

        public ChunkStat GetResource(ChunkStat stat)
        {
            var code = stat.Code;
            if (!_pools.ContainsKey(code))
            {
                _pools[code] = new Queue<ChunkStat>();
            }

            if (_pools[code].Count > 0)
            {
                var resource = _pools[code].Dequeue();
                resource.gameObject.SetActive(true);
                _activeResources.Add(resource);
                return resource;
            }
            else
            {
                var resource = Object.Instantiate(stat);
                _activeResources.Add(resource);
                return resource;
            }
        }

        public void ReloadResources()
        {
            foreach (var resource in _activeResources)
            {
                string code = resource.Code;
                resource.gameObject.SetActive(false);
                _pools[code].Enqueue(resource);
            }

            _activeResources.Clear();
        }

        public void ReleaseResource(ChunkStat resource)
        {
            string code = resource.Code;
            resource.gameObject.SetActive(false);
            _pools[code].Enqueue(resource);
            _activeResources.Remove(resource);
        }
    }
}