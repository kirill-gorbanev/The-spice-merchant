using System;
using UniRx;
using UnityEngine;

namespace Code.Enemy.MovesEnemy.Add
{
    public class ViewMode : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetView(Color color)
        {
            spriteRenderer ??= GetComponent<SpriteRenderer>();
            spriteRenderer.color = color;
        }

        public void Timer(float time, Action callback)
        {
            Observable.Interval(TimeSpan.FromSeconds(time))
                .Subscribe(_ => callback())
                .AddTo(this);
        }
    }
}