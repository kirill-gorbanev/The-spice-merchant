using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Code.Roguelike.PrimitiveInventory
{
    [CreateAssetMenu(menuName = "InventoryConfig", fileName = "InventoryConfig")]
    public class InventoryConfig : SerializedScriptableObject
    {
        [DictionaryDrawerSettings(DisplayMode = DictionaryDisplayOptions.Foldout)]
        public Dictionary<string, IResource> Config;
    }
}