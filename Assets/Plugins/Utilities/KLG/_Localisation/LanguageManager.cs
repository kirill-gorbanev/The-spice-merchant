using UnityEngine;
using System.Collections.Generic;
using System.Linq;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KreizTranslation
{
    public class LanguageManager : MonoBehaviour
    {
        public const string DEFAULT_LANG = "en"; // Use standard two-letter codes in uppercase
#if UNITY_EDITOR
        public string EDITOR_LANGUAGE = "ru";
#endif

        public static LanguageManager Instance; 
        public delegate void OnChangeLang();
        public OnChangeLang onChangeLang;

        public TMPro.TMP_FontAsset _Font;
        public Font _Legacy_Font;

        // List of available languages
        [SerializeField]
        public List<Language> languages = new List<Language>();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject); // Optional, if you want to persist between scenes
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Load languages from the ScriptableObject if the list is empty
            if (languages.Count == 0)
            {
                LoadLanguagesFromSO();
            }

#if UNITY_EDITOR
            if (SetLanguage(EDITOR_LANGUAGE))
                return;
#endif


#if UNITY_WEBGL
            if (Playgama.Bridge.platform.id == "vk")
            {
                if (SetLanguage("ru"))
                {
                    return;
                }
            }
            if (SetLanguage(Playgama.Bridge.platform.language))
                return;   
#endif

            string systemLangCode = GetSystemLanguageCode();

            // Try to set the language based on the system language
            if (!PlayerPrefs.HasKey("Language"))
            {
                if (SetLanguage(systemLangCode))
                {
                    return;
                }
                else
                {
                    // Fallback to default language
                    SetLanguage(DEFAULT_LANG);
                }
            }
            else
            {
                // Language is already set in PlayerPrefs, ensure it's valid
                string savedLang = PlayerPrefs.GetString("Language");
                if (!IsLanguageEnabled(savedLang))
                {
                    SetLanguage(DEFAULT_LANG);
                }
            }
        }

        // Load languages from LanguageCollectionSO
        public void LoadLanguagesFromSO()
        {
            var languageCollection = Resources.Load<LanguageCollectionSO>("Languages");
            if (languageCollection == null)
            {
                Debug.LogError("LanguageCollectionSO not found in Resources folder. Please ensure it is located in a Resources folder and named 'Languages'.");
                return;
            }

            languages.Clear();
            foreach (var code in languageCollection.languagesCodes)
            {
                languages.Add(new Language(code.ToLower(), code.ToLower(), true));
            }

#if UNITY_EDITOR
            // Mark the object as dirty to save changes
            EditorUtility.SetDirty(this);
#endif
        }

        // Get the system language code
        private string GetSystemLanguageCode()
        {
            SystemLanguage sysLang = Application.systemLanguage;

            switch (sysLang)
            {
                case SystemLanguage.Russian:
                    return "ru";
                case SystemLanguage.English:
                    return "en";
                case SystemLanguage.Spanish:
                    return "es";
                case SystemLanguage.German:
                    return "de";
                case SystemLanguage.Turkish:
                    return "tr";
                case SystemLanguage.Japanese:
                    return "ja";
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional:
                case SystemLanguage.Chinese:
                    return "zh";
                case SystemLanguage.Indonesian:
                    return "id";
                case SystemLanguage.French:
                    return "fr";
                case SystemLanguage.Hindi:
                    return "hi";
                case SystemLanguage.Arabic:
                    return "ar";
                default:
                    return DEFAULT_LANG;
            }
        }

        // Set the language based on the code
        public bool SetLanguage(string langCode)
        {
            if (IsLanguageEnabled(langCode))
            {
                PlayerPrefs.SetString("Language", langCode);
                RefreshAll();
                return true;
            }
            return false;
        }

        // Check if a language is enabled
        public bool IsLanguageEnabled(string langCode)
        {
            foreach (var lang in languages)
            {
                if (lang.code == langCode && lang.enabled)
                {
                    return true;
                }
            }
            return false;
        }

        void RefreshAll()
        {
            TextLanguage[] texts = FindObjectsOfType<TextLanguage>();
            for (int i = 0; i < texts.Length; i++)
            {
                texts[i].RefreshText();
            }

            ImageLanguage[] imgs = FindObjectsOfType<ImageLanguage>();
            for (int i = 0; i < imgs.Length; i++)
            {
                imgs[i].RefreshImage();
            }

            LanguagePickPanel lpp = FindObjectOfType<LanguagePickPanel>();
            if (lpp != null) lpp.HidePanel();
            onChangeLang?.Invoke();
        }

        public static string GetLanguage()
        {
            return PlayerPrefs.GetString("Language", DEFAULT_LANG);
        }

        // Optional helper methods to check the current language
        public static bool IsLanguage(string langCode)
        {
            return GetLanguage() == langCode;
        }


#if UNITY_EDITOR
        [SerializeField] string _allCharactersCollection = "";
        const string _alwaysIncludeChars = "\n\"'/+-=()!?:,.$%&*_#♥ 0123456789qwertyuiopasdfghjklzxcvbnmйцукенгшщзхфывапролджэячсмитьбю";
        public void CreateCharsString()
        {
            // Use a set to keep characters unique
            HashSet<char> characterSet = new HashSet<char>();

            // 1. Add alwaysIncludeChars (in both lowercase and uppercase)
            foreach (char c in _alwaysIncludeChars)
            {
                characterSet.Add(char.ToLowerInvariant(c));
                characterSet.Add(char.ToUpperInvariant(c));
            }

            // 2. Find all TextLanguage objects in the scene
            TextLanguage[] textLangs = FindObjectsOfType<TextLanguage>();

            // 3. For each TextLanguage, collect text from every "enabled" language’s translation
            foreach (TextLanguage textLang in textLangs)
            {
                // Safety check
                if (textLang._text == null)
                    continue;

                foreach (var lang in languages)
                {
                    if (!lang.enabled)
                        continue;

                    // Pull out the translation in that language
                    string translation = textLang._text.GetTranslation(lang.code);
                    if (!string.IsNullOrEmpty(translation))
                    {
                        foreach (char c in translation)
                        {
                            characterSet.Add(c);
                        }
                    }
                }
            }

            // (Optionally) Sort them by code (ASCII/Unicode) so it’s easier to read
            // Remove the .OrderBy(...) if you want them unsorted
            var sortedCharacters = characterSet.OrderBy(c => c).ToArray();

            // 4. Convert set/array to string and assign to _allCharactersCollection
            _allCharactersCollection = new string(sortedCharacters);

            // 5. Log it and mark as dirty so the value is saved
            Debug.Log("Generated character set:\n" + _allCharactersCollection);
            EditorUtility.SetDirty(this);
            EditorGUIUtility.systemCopyBuffer = _allCharactersCollection;
        }
        [CustomEditor(typeof(LanguageManager))]
        public class LanguageManagerEditor : Editor
        {
            public override void OnInspectorGUI()
            {
                DrawDefaultInspector();

                LanguageManager myScript = (LanguageManager)target;
                if (GUILayout.Button("Load Languages from SO"))
                {
                    myScript.LoadLanguagesFromSO();
                }
                if (GUILayout.Button("Copy characters string for TMP_Asset"))
                {
                    myScript.CreateCharsString();
                }
            }
        }
#endif
    }

    [System.Serializable]
    public class Language
    {
        public string code;
        public string displayName;
        public bool enabled;

        public Language(string code, string displayName, bool enabled)
        {
            this.code = code;
            this.displayName = displayName;
            this.enabled = enabled;
        }
    }
}
