using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

namespace Code.Roguelike.PrimitiveInventory
{
    public class SpawnResources : IInitializable, IDisposable
    {
        [Inject] private readonly ChunkGenerateGrid _chunkGrid;
        [Inject] private readonly InventoryConfig _inventoryConfig;
        [Inject] private readonly NoiseGenerate _noise;
        [Inject] private readonly PoolManagerResources _poolManagerResources;
        [Inject(Id = "Res")] private readonly ChunkConfig _chunkConfig;

        private readonly CompositeDisposable _disposable = new();

        private readonly HashSet<Vector2Int> _delta =new();

        public void Initialize()
        {
            _chunkGrid.OnGenerateCmd.Subscribe(_ =>
            {
                _poolManagerResources.ReloadResources();
                foreach (var point in _chunkGrid.LoadChunks)
                {
                    var i = _chunkConfig.GetPrefabForNoise(_noise.GetCalcNoise(point));
                    if (i is not ChunkCode p || _delta.Contains(point))
                        continue;
                    var r = _poolManagerResources.GetResource(p.Code);
                    r.transform.position = new(point.x, point.y);
                    r.CodePos = point;
                }
            }).AddTo(_disposable);
        }

        public void ReleaseResource(ITargetResource resource)
        {
            _delta.Add(resource.CodePos);
            _poolManagerResources.ReleaseResource(resource);
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }

    public class PoolManagerResources
    {
        private readonly Dictionary<string, Queue<ITargetResource>> _pools = new();

        public readonly List<ITargetResource> _activeResources = new();
        [Inject] private readonly InventoryConfig _inventoryConfig;

        public ITargetResource GetResource(string code)
        {
            if (!_pools.ContainsKey(code))
            {
                _pools[code] = new Queue<ITargetResource>();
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
                var resource = _inventoryConfig.Config[code].SpawnInstanceResource(code);
                _activeResources.Add(resource);
                return resource;
            }
        }

        public void ReloadResources()
        {
            foreach (var resource in _activeResources)
            {
                var code = resource.Code;
                resource.gameObject.SetActive(false);
                _pools[code].Enqueue(resource);
            }

            _activeResources.Clear();
        }

        public void ReleaseResource(ITargetResource resource)
        {
            var code = resource.Code;
            resource.gameObject.SetActive(false);
            _pools[code].Enqueue(resource);
            _activeResources.Remove(resource);
        }
    }
}