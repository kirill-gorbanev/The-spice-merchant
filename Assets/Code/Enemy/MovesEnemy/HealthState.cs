using UnityEngine;

namespace Code.Enemy.MovesEnemy
{
    public class HealthState : IState
    {     public override string ToString() => "HealthState";
        [SerializeField] private Range initHealth;

        [field: SerializeField] public float Health { get; set; }

        public void Damage(float value) => Health -= value;

        public IState Copy(Vector2 initPos)
        {
            var t = new HealthState();
            t.initHealth = initHealth;
            return t;
        }

        public void Init()
        {
            Health = initHealth.NewValue();
        }
    }
}