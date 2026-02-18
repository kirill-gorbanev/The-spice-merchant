using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Code.PlayerSystems
{
    [CreateAssetMenu(fileName = "ConfigMove", menuName = "ConfigMove")]
    public class ConfigMove : SerializedScriptableObject
    {
        public float speedMove;
        public float speedRotate;

        public List<IModeStat<float>> modeSpeedMove;
        public List<IModeStat<float>> modeSpeedRotate;
    }
}