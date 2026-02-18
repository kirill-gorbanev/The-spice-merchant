using System;
using Code.Enemy.MovesEnemy;
using Code.Roguelike;
using Sirenix.OdinInspector;
using UniRx;
using UnityEngine;
using Zenject;
using IState = Code.Enemy.MovesEnemy.IState;
using Random = UnityEngine.Random;
using Vector2 = System.Numerics.Vector2;

namespace Code.Enemy
{
    public class CreateEnemyChunk : SerializedMonoBehaviour
    {
        [SerializeField] private StateNode[] matrix;

        [Space(4)] [SerializeField] private AnimationCurve distributionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField] private EnemyChunk[] ranger;
        [SerializeField] private Vector2[] spawnRules;
        [SerializeField] private GameObject prefabView;

        [Inject] private readonly SystemAPI _systemAPI;
        [Inject] private readonly ChunkGenerateGrid _chunkGenerateGrid;
        [Inject] private readonly NoiseGenerate _noiseGenerate;

        [Serializable]
        public struct EnemyChunk
        {
            public Vector3[] position;
            public int[] range;
        }

        private void OnValidate()
        {
            GenerateSpawnRules();
        }

        private void GenerateSpawnRules()
        {
            int count = ranger.Length;
            spawnRules = new Vector2[count];
            for (int i = 0; i < count; i++)
                spawnRules[i] = new Vector2(distributionCurve.Evaluate((float)i / count),
                    distributionCurve.Evaluate((float)(i + 1) / count));
        }

        private void Start()
        {
            _chunkGenerateGrid.OnGenerateCmd.Subscribe(_ =>
            {
                foreach (var pos in _chunkGenerateGrid.LoadChunks)
                    Spawn(pos, _noiseGenerate.GetCalcNoise(pos));
            }).AddTo(this);
        }

        public GameObject[] Spawn(Vector2Int positionChunk, float r)
        {
            int id = 0;
            for (; id < ranger.Length; id++) 
                if (spawnRules[id].X <= r && spawnRules[id].Y > r)
                    break;
            var c = ranger[id];
            for (int i = 0; i < c.range.Length; i++)
            {
                var t = matrix[c.range[i]];

                GameObject item = Instantiate(prefabView);
                var initPos = new Vector3(positionChunk.x, positionChunk.y) + c.position[i];
                item.transform.position = initPos;

                if (t._state != null)
                {
                    AddComponentIfValid(item, t._state, initPos, id);

                    if (t.variantState != null && t.variantState.Length > 0)
                        foreach (var node in t.variantState)
                        {
                            ApplyRandomComponents(item, node, initPos, id);
                        }

                    if (t.variantEffect != null && t.variantEffect.Length > 0)
                        foreach (var node in t.variantEffect)
                        {
                            ApplyRandomEffects(item, node, initPos, id);
                        }
                }
            }

            return null;
        }

        private void ApplyRandomComponents(GameObject item, StateNode node, Vector3 initPos, int id)
        {
            if (node == null) return;

            AddComponentIfValid(item, node._state, initPos, id);

            if (node.variantState is { Length: > 0 })
            {
                var randomState = node.variantState[Random.Range(0, node.variantState.Length)];
                ApplyRandomComponents(item, randomState, initPos, id);
            }

            if (node.variantEffect is { Length: > 0 })
            {
                var randomEffect = node.variantEffect[Random.Range(0, node.variantEffect.Length)];
                ApplyRandomEffects(item, randomEffect, initPos, id);
            }
        }

        private void ApplyRandomEffects(GameObject item, EffectNode node, Vector3 initPos, int id)
        {
            if (node == null) return;

            AddComponentIfValid(item, node._effect, initPos, id);

            if (node.variantEffect is { Length: > 0 })
            {
                var randomChild = node.variantEffect[Random.Range(0, node.variantEffect.Length)];
                ApplyRandomEffects(item, randomChild, initPos, id);
            }
        }

        private void AddComponentIfValid(GameObject go, IState typeOld, Vector3 initPos, int id)
        {
            if (typeOld == null) return;

            IState type = typeOld.Copy(initPos);
            var t = type.GetTypes();
            if (t is { Count: > 0 })
                foreach (var tr in t)
                {
                    type.Load(go.TryGetComponent(tr, out var component)
                        ? component
                        : go.gameObject.AddComponent(tr));
                }

            type.Init();
            go.name += type + " | "; 

            // go.States.Add(c);
            _systemAPI.AddNewState.Execute((go, type)); // Оценка на попадание в архетип!!! - что бы получить таблицу без перебора и пост перебора!!! а еще надо выбирать количество архетипов и распределить их так, что бы сформировать функцию оценки!!! 
            _systemAPI.AddStateParam.Execute((go, id,type));
        }
    }

    [Serializable]
    public class StateNode
    {
        [SerializeReference] public IState _state;

        [SerializeReference] public StateNode[] variantState;

        [SerializeReference] public EffectNode[] variantEffect;
        //     public PrefabNode[] variantPrefab;
    }

    [Serializable]
    public class EffectNode
    {
        [SerializeReference] public IState _effect;

        [SerializeReference] public EffectNode[] variantEffect;
    }

    [Serializable]
    public class PrefabNode
    {
        [SerializeReference] public IState prefab;

        public EffectNode[] es;
        public StateNode[] ns;
    }
}