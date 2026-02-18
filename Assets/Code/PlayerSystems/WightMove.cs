using System;
using System.Linq;
using Code.Enemy.MovesEnemy;
using Code.Enemy.MovesEnemy.Add;
using UnityEngine;

namespace Code.PlayerSystems
{
    [Serializable]
    public struct WightMove
    {
        public ContainerStats Stats;
        public ViewMode viewMode;

        private WightStat _wightStat;

        public void Start()
        {
            if (Stats.States.First(e => e is WightStat) is WightStat w)
            {
                _wightStat = w;
                _wightStat?.Load(viewMode);
            }
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (Input.GetKey(KeyCode.LeftShift))
                    _wightStat.Last();
                else
                    _wightStat.Next();
            }
        }
    }
}