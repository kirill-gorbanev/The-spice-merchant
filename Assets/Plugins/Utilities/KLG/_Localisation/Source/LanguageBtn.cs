using UnityEngine;

namespace KreizTranslation
{
    public class LanguageBtn : MonoBehaviour
    {
        [SerializeField]
        private string languageCode;

        private void Start()
        {
            if (LanguageManager.Instance != null)
            {
                bool isLanguageEnabled = LanguageManager.Instance.IsLanguageEnabled(languageCode);
                gameObject.SetActive(isLanguageEnabled);
            }
            else
            {
                Debug.LogWarning("LanguageManager instance not found.");
                gameObject.SetActive(false);
            }
        }

        public void OnClick_SetLanguage()
        {
            if (LanguageManager.Instance != null)
            {
                if (!LanguageManager.Instance.SetLanguage(languageCode))
                {
                    Debug.LogWarning($"Language {languageCode} is not enabled.");
                }
            }
            else
            {
                Debug.LogWarning("LanguageManager instance not found.");
            }
        }
    }
}
