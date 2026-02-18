using UnityEngine;

namespace KreizTranslation
{
    public class NameTag : MonoBehaviour
    {
        public TranslatableString Name;
        public string GetName()
        {
            return Name.GetString();
        }
    }
}
