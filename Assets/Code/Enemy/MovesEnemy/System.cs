using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

namespace Code.Enemy.MovesEnemy
{
    public class SystemAPI
    {
        public readonly ReactiveCommand<(GameObject e, IState s)> AddNewState = new();
        public readonly ReactiveCommand<(GameObject e, int h, IState s)> AddStateParam = new();
        public readonly ReactiveCommand<GameObject> RemoveEntity = new();
    }

    public abstract class BaseSystem<T> : IInitializable, IDisposable
        where T : IState
    {
        [Inject] protected readonly SystemAPI System;

        protected readonly CompositeDisposable Disposable = new();

        protected readonly ReactiveCollection<T> CurrentState = new();
        protected readonly List<GameObject> CurrentEntity = new();

        public virtual void Initialize()
        {
            System.AddNewState
                .Where(e => e.s is T) 
                .Subscribe(state =>
                {
                    CurrentState.Add((T)state.s);
                    CurrentEntity.Add(state.e);
                }).AddTo(Disposable);
            
            System.RemoveEntity.Subscribe(e =>
            {
                var i = CurrentEntity.IndexOf(e);
                
                foreach (var vType in CurrentState[i].GetTypes())
                {
                    if (e.TryGetComponent(vType, out var component))
                        UnityEngine.Object.Destroy(component);
                }
                
                CurrentState.RemoveAt(i);
                CurrentEntity.RemoveAt(i);
            }).AddTo(Disposable);
        }


        public void Dispose()
        {
            Disposable?.Dispose();
        }
    }

    public abstract class BaseSystem<T, Q> : IInitializable, IDisposable
        where T : IState where Q : IState
    {
        [Inject] protected readonly SystemAPI System;

        protected readonly CompositeDisposable Disposable = new();

        protected readonly ReactiveCollection<(T t, Q q)> CurrentState = new();
        protected readonly List<GameObject> CurrentEntity = new();

        private int? _idDetect;
        private IState _currentState1;
        private IState _currentState2;

        public virtual void Initialize()
        {
            System.AddStateParam
                .Where(e => e.s is Q or T && (_idDetect == null || _idDetect != null && _idDetect == e.h))
                .Subscribe(
                    e =>
                    {
                        if (e.s is T ts)
                            _currentState1 = ts;
                        else if (e.s is Q qs)
                            _currentState2 = qs;

                        if (_currentState1 is T t && _currentState2 is Q q)
                        {
                            _idDetect = e.h;

                            CurrentState.Add((t, q));
                            CurrentEntity.Add(e.e);

                            _currentState1 = null;
                            _currentState2 = null;
                        }
                    }).AddTo(Disposable);

            System.RemoveEntity.Subscribe(e =>
            {
                var i = CurrentEntity.IndexOf(e);
                
                foreach (var vType in CurrentState[i].t.GetTypes())
                {
                    if (e.TryGetComponent(vType, out var component))
                        UnityEngine.Object.Destroy(component);
                }
                
                CurrentState.RemoveAt(i);
                CurrentEntity.RemoveAt(i);
            }).AddTo(Disposable);
        }

        public void Dispose()
        {
            Disposable?.Dispose();
        }
    }
}