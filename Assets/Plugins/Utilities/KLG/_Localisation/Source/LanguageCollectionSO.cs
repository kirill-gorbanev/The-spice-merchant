using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Languages", menuName = "Kreiz/LanguagesSO")]
public class LanguageCollectionSO : ScriptableObject
{
    public List<string> languagesCodes = new List<string>();
}
