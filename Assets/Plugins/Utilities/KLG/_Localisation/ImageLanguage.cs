using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KreizTranslation
{
    [RequireComponent(typeof(Image))]
    public class ImageLanguage : MonoBehaviour
    {
        [Tooltip("List of language sprites. Assign each language code with its corresponding sprite.")]
        [SerializeField]
        private List<LanguageSprite> languageSprites = new List<LanguageSprite>();

        private Image imgComponent;

        private void Awake()
        {
            imgComponent = GetComponent<Image>();
            if (imgComponent == null)
            {
                Debug.LogError("ImageLanguage requires an Image component.");
            }
        }

        private void OnEnable()
        {
            RefreshImage();
        }

        public void RefreshImage()
        {
            string currentLang = LanguageManager.GetLanguage();

            // Find the LanguageSprite that matches the current language code
            LanguageSprite matchedLanguage = languageSprites.Find(lang => lang.languageCode.Equals(currentLang, System.StringComparison.OrdinalIgnoreCase));

            if (matchedLanguage != null && matchedLanguage.sprite != null)
            {
                ChangeImageTo(matchedLanguage.sprite);
            }
            else
            {
                Debug.LogWarning($"No sprite found for language code: {currentLang}. Ensure that the language is enabled and a sprite is assigned.");
            }
        }

        private void ChangeImageTo(Sprite newSprite)
        {
            if (imgComponent != null)
            {
                imgComponent.sprite = newSprite;
            }
        }
#if UNITY_EDITOR
        [CustomEditor(typeof(ImageLanguage))]
        public class ImageLanguageEditor : Editor
        {
            public override void OnInspectorGUI()
            {
                DrawDefaultInspector();

                ImageLanguage script = (ImageLanguage)target;

                if (GUILayout.Button("Load Sprites from LanguageCollectionSO"))
                {
                    LoadSpritesFromSO(script);
                }
            }

            private void LoadSpritesFromSO(ImageLanguage script)
            {
                var languageCollection = Resources.Load<LanguageCollectionSO>("Languages");
                if (languageCollection == null)
                {
                    Debug.LogError("LanguageCollectionSO not found in Resources folder. Please ensure it is located in a Resources folder and named 'Languages'.");
                    return;
                }

                foreach (var lang in languageCollection.languagesCodes)
                {
                    // Check if the language already has a sprite assigned
                    if (!script.languageSprites.Exists(ls => ls.languageCode.Equals(lang, System.StringComparison.OrdinalIgnoreCase)))
                    {
                        // Add a new LanguageSprite entry
                        script.languageSprites.Add(new LanguageSprite
                        {
                            languageCode = lang,
                            sprite = null // Assign manually after loading
                        });
                    }
                }

                // Remove any sprites that are no longer in LanguageCollectionSO
                script.languageSprites.RemoveAll(ls => !languageCollection.languagesCodes.Exists(lang => lang.Equals(ls.languageCode, System.StringComparison.OrdinalIgnoreCase)));

                EditorUtility.SetDirty(script);
                Debug.Log("Sprites loaded from LanguageCollectionSO. Please assign the corresponding sprites in the Inspector.");
            }
        }
#endif
    }
    [System.Serializable]
    public class LanguageSprite
    {
        [HideInInspector]
        [Tooltip("ISO 639-1 Language Code (e.g., EN, RU, ES)")]
        public string languageCode;

        [Tooltip("Sprite to display for the corresponding language")]
        public Sprite sprite;
    }
}