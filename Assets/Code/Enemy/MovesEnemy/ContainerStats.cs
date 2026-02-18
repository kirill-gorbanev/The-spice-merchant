using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Code.Enemy.MovesEnemy
{
    public class ContainerStats : SerializedMonoBehaviour
    {
        public List<IState> States = new();

        private void Awake()
        {
            foreach (var i in States)
            {
                i.Init();
            }
        }
    }
}