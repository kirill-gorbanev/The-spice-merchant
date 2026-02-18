using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Code.Enemy.MovesEnemy.Add
{
    public class Connect : MonoBehaviour
    {
        public void Init(Action<Collider2D> s)
        {
            gameObject.OnTriggerEnter2DAsObservable()
                .Subscribe(e => s(e))
                .AddTo(this);
            gameObject.OnCollisionEnter2DAsObservable()
                .Subscribe(e => s(e.collider))
                .AddTo(this);
        }
    }
}