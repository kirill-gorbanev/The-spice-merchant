using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Enemy.MovesEnemy
{
    public interface IState
    {
        public List<Type> GetTypes() => null;

        public IState Copy(Vector2 initPos);

        public IState Load<T>(T typesOut)
        {
            return this;
        }

        public void Init()
        {
        }
    }

    [Serializable]
    public struct Range
    {
        [SerializeField] private float min;
        [SerializeField] private float max;

        private float? _value;

        public float Value() => _value ??= Random.Range(min, max);
        public float NewValue() => (float)(_value = Random.Range(min, max));
    }
}