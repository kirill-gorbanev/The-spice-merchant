using UnityEngine;

namespace Code.Enemy.MovesEnemy.Add
{
   
    public class MoveTargets : MonoBehaviour
    {
        [field: SerializeField] public Transform[] Waypoints { get; private set; }
    }

}