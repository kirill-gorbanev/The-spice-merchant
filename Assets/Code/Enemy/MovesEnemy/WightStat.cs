using System;
using System.Collections.Generic;
using Code.Enemy.MovesEnemy.Add;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Enemy.MovesEnemy
{
    public enum EWight
    {
        None = 0,
        Up = 1,
        Center = 2,
        Down = 3
    }

    public class WightStat : IState
    {
        public override string ToString() => "WightStat";
        public EWight Wight { get; set; }

        public Color[] colors;
        private int _maxWight;
        public ViewMode viewMode { get; private set; }

        public List<Type> GetTypes() => new() { typeof(ViewMode) };

        public IState Copy(Vector2 initPos)
        {
            var w = new WightStat();
            w.colors = colors;
            return w;
        }

        public IState Load<T>(T typesOut)
        {
            if (typesOut is ViewMode sr)
            {
                viewMode = sr;

                _maxWight = Enum.GetValues(typeof(EWight)).Length;
                Wight = (EWight)Random.Range(1, _maxWight);
                viewMode.SetView(colors[(int)Wight]);
            }

            return this;
        }

        public void Next()
        {
            int index = (int)Wight;
            index++;
            if (index > _maxWight-1)
                index = 1;
            index = Mathf.Clamp(index, 1, _maxWight - 1);
            Wight = (EWight)index;
            viewMode.SetView(colors[index]);
        }

        public void Last()
        {
            int index = (int)Wight;
            index--;
            if (index < 1)
                index = _maxWight - 1;
            index = Mathf.Clamp(index, 1, _maxWight - 1);
            Wight = (EWight)index;
            viewMode.SetView(colors[index]);
        }
    }
}