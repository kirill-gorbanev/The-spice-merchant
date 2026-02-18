using System;
using System.Collections.Generic;
using System.Linq;
using Code.Enemy.MovesEnemy.Add;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Code.Enemy.MovesEnemy
{
    public abstract class BaseMoveState : IState
    {
        public override string ToString() => "BaseMoveState";
        [field: SerializeField] public Range Speed { get; set; }

        public Rigidbody2D Rigidbody { get; private set; }
        public Vector2 initPos;

        public virtual List<Type> GetTypes() => new() { typeof(Rigidbody2D) };

        public abstract IState Copy(Vector2 initPos);

        public virtual IState Load<T>(T typesOut)
        {
            if (typesOut is Rigidbody2D rd)
                Rigidbody = rd;

            return this;
        }

        public virtual void Init()
        {
        }
    }

    public sealed class MoveCycleOnTargetsState : BaseMoveState
    {
        public override string ToString() => "MoveCycleOnTargetsState";
        [SerializeField] private MoveTargets targets;

        public int CurrentIndex;
        public Vector3[] Waypoints { get; private set; }

        public override IState Copy(Vector2 initPos)
        {
            var t = new MoveCycleOnTargetsState();
            t.Speed = Speed;
            t.targets = targets;
            t.initPos = initPos;
            return t;
        }

        public override void Init()
        {
            Waypoints = targets.Waypoints.Select(e => e.position).ToArray();
        }
    }

    public sealed class MoveCycleState : BaseMoveState
    {
        public override string ToString() => "MoveCycleState";
        [SerializeField] private int countPoint;
        [SerializeField] private float radius;

        public Vector3[] Waypoints { get; private set; }

        public int CurrentIndex;

        public override IState Copy(Vector2 initPos)
        {
            var t = new MoveCycleState();
            t.Speed = Speed;
            t.countPoint = countPoint;
            t.radius = radius;
            t.initPos = initPos;

            return t;
        }

        public override void Init()
        {
            Waypoints = new Vector3[countPoint];
            for (int i = 0; i < countPoint; i++)
                Waypoints[i] = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)) * radius;
        }
    }

    public class MoveSystem : BaseSystem<MoveCycleState>, IFixedTickable
    {
        public void FixedTick()
        {
            foreach (var state in CurrentState)
            {
                var currentTarget = (Vector3)state.initPos + state.Waypoints[state.CurrentIndex];
                var direction = ((Vector2)currentTarget - state.Rigidbody.position).normalized;
                var movement = direction * (state.Speed.Value() * Time.fixedDeltaTime);
                state.Rigidbody.linearVelocity = movement;

                if (Vector2.Distance(state.Rigidbody.position, currentTarget) < 0.1f)
                    state.CurrentIndex = (state.CurrentIndex + 1) % state.Waypoints.Length;
            }
        }
    }

    public class MoveOnTargetsSystem : BaseSystem<MoveCycleOnTargetsState>, IFixedTickable
    {
        public void FixedTick()
        {
            foreach (var state in CurrentState)
            {
                var currentTarget = state.Waypoints[state.CurrentIndex];
                var direction = ((Vector2)currentTarget - state.Rigidbody.position).normalized;
                var movement = direction * (state.Speed.Value() * Time.fixedDeltaTime);
                state.Rigidbody.linearVelocity = movement;

                if (Vector2.Distance(state.Rigidbody.position, currentTarget) < 0.1f)
                    state.CurrentIndex = (state.CurrentIndex + 1) % state.Waypoints.Length;
            }
        }
    }
}