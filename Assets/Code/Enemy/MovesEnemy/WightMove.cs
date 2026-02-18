using UniRx;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Code.Enemy.MovesEnemy
{
    public class WightMove : IState
    {public override string ToString() => "WightMove";
        public float timeMoveWight;

        public IState Copy(Vector2 initPos) => new WightMove { timeMoveWight = timeMoveWight };
    }

    public class MoveWightSystem : BaseSystem<WightMove, WightStat>
    {
        public override void Initialize()
        {
            CurrentState.ObserveAdd()
                .Subscribe(e => e.Value.q.viewMode.Timer(e.Value.t.timeMoveWight, e.Value.q.Next))
                .AddTo(Disposable);

            base.Initialize();
        }
    }
}