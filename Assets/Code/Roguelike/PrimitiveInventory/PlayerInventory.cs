 using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Code.Roguelike.PrimitiveInventory
{
    public abstract class ITargetResource : MonoBehaviour
    {
        public abstract string Code { get; }
        public abstract Vector2Int CodePos { get; set; }

        public abstract ITargetResource Init(string code);
        public abstract string Puck();
    }

    public interface IResource
    {
        public ITargetResource SpawnInstanceResource(string code);
    }

    [Serializable]
    public class Resource : IResource
    {
        [SerializeField] private ITargetResource prefabResource;


        public ITargetResource SpawnInstanceResource(string code) => Object.Instantiate(prefabResource).Init(code);

        public ITargetResource GetPrefab() => prefabResource;
    }

    public class PlayerInventory : SerializedMonoBehaviour
    {
        [SerializeField] private Dictionary<IResource, int> inventory = new();

        [Inject] private readonly InventoryConfig _inventoryConfig;
        [Inject] private readonly SpawnResources _spawnResources;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out ITargetResource item))
            {
                var i = _inventoryConfig.Config[item.Puck()];
                _spawnResources.ReleaseResource(item);
                if (!inventory.TryAdd(i, 1))
                    inventory[i]++;
            }
        }
    }
}