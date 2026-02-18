using UnityEngine;
using UnityEngine.Pool;

public class PoolChunk : MonoBehaviour
{
    public enum PoolType
    {
        Stack,
        LinkedList
    }

    [SerializeField] private PoolType poolType;
    [SerializeField] private bool collectionChecks = true;
    [SerializeField] private int maxPoolSize = 10;

    private IObjectPool<Transform> m_Pool;

    public IObjectPool<Transform> Pool
    {
        get
        {
            if (m_Pool == null)
            {
                if (poolType == PoolType.Stack)
                    m_Pool = new ObjectPool<Transform>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool,
                        OnDestroyPoolObject, collectionChecks, 10, maxPoolSize);
                else
                    m_Pool = new LinkedPool<Transform>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool,
                        OnDestroyPoolObject, collectionChecks, maxPoolSize);
            }

            return m_Pool;
        }
    }

    private Transform CreatePooledItem() => new GameObject("Pooled Particle System").transform;

    private void OnReturnedToPool(Transform system) => system.gameObject.SetActive(false);

    private void OnTakeFromPool(Transform system) => system.gameObject.SetActive(true);

    private void OnDestroyPoolObject(Transform system) => Destroy(system.gameObject);
}