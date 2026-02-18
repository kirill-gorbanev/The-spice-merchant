using Code.Enemy.MovesEnemy;
using Code.Roguelike.PrimitiveInventory;
using UnityEngine;
using Zenject;

namespace Code.Roguelike
{
    public class Boot : MonoInstaller
    {
        [SerializeField] private ChunkGenerateGrid chunkGrid;
        [SerializeField] private NoiseGenerate noise;
        [SerializeField] private ChunkConfig chunkConfigPlane;
        [SerializeField] private ChunkConfig chunkConfigRes;
        [SerializeField] private InventoryConfig inventory;

        public override void InstallBindings()
        {
            Container.BindInstance(inventory).AsSingle();
            Container.BindInstance(chunkConfigRes).WithId("Res").AsTransient();
            Container.BindInstance(chunkConfigPlane).WithId("Plane").AsTransient();

            Container.BindInstance(chunkGrid).AsSingle();
            Container.BindInstance(noise).AsSingle();

            Container.Bind<PoolManagerResources>().FromNew().AsSingle();
            Container.Bind<PoolManager>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<SpawnResources>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<SpawnChunk>().FromNew().AsSingle();
            
            RegSystems();
        }

        private void RegSystems()
        {
            Container.BindInterfacesAndSelfTo<SystemAPI>().FromNew().AsSingle();
            
            Container.BindInterfacesAndSelfTo<MoveSystem>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<MoveOnTargetsSystem>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<DamageWightContactSystem>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<MoveWightSystem>().FromNew().AsSingle();
        }
    }
}