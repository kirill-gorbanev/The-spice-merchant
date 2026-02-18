using System;
using System.Collections.Generic;
using System.Linq;
using Code.Enemy.MovesEnemy.Add;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Code.Enemy.MovesEnemy
{
    public struct DamageState : IState
    {        public override string ToString() => "DamageState";

        [field: SerializeField] public Range Damage { get; private set; }

        public Connect _connect { get; private set; }

        public List<Type> GetTypes() => new() { typeof(Connect) };

        public IState Copy(Vector2 initPos)
        {
            var t = new DamageState();
            t.Damage = Damage;
            return t;
        }

        public IState Load<T>(T typesOut)
        {
            if (typesOut is Connect c)
                _connect = c;

            return this;
        }
    }

    public class DamageWightContactSystem : BaseSystem<DamageState, WightStat>
    {
        public override void Initialize()
        {
            CurrentState.ObserveAdd()
                .Subscribe(c => c.Value.t._connect.Init(e => Damage(e, c.Value)))
                .AddTo(Disposable);
            
            base.Initialize();
        }

        private void Damage(Collider2D other, (DamageState d, WightStat w) p)
        {
            if (other.TryGetComponent(out ContainerStats c))
            {
                if (c.States.Find(e => e is WightStat) is WightStat w)
                    if (w.Wight != p.w.Wight)
                        return;

                if (c.States.Find(e => e is HealthState) is HealthState hp)
                    hp.Damage(p.d.Damage.Value());
            }
        }
    }
}