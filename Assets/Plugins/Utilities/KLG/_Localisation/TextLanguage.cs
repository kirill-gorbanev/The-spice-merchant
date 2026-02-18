using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KreizTranslation
{
    public class TextLanguage : MonoBehaviour
    {
        public TranslatableString _text;
        private string curTextLang = "-";

        void Start()
        {
            // Ensure translations are loaded
            _text.LoadTranslations();

            RefreshText();
        }

        private void OnEnable()
        {
            if (LanguageManager.Instance)
                RefreshText();
        }

        public void RefreshText()
        {
            string langCode = LanguageManager.GetLanguage();
            if (langCode == curTextLang) return;

            if (TryGetComponent(out TMP_Text tmpCtext) && LanguageManager.Instance)
            {
                tmpCtext.font = LanguageManager.Instance._Font;
            }
            else if (TryGetComponent(out Text legacyCtext) && LanguageManager.Instance)
            {
                legacyCtext.font = LanguageManager.Instance._Legacy_Font;
            }

            ChangeTextTo(_text.GetString());
            curTextLang = langCode;
        }

        void ChangeTextTo(string newText)
        {
            if (TryGetComponent<TMP_Text>(out TMP_Text tmpCtext))
            {
                tmpCtext.text = newText;
            }
            else if (TryGetComponent<Text>(out Text uiCtext))
            {
                uiCtext.text = newText;
            }
        }

        public void TranslateFromRU()
        {
            _text.TranslateFromRU(this, MainLanguageTranslated);
        }

        public void TranslateFromEN()
        {
            _text.TranslateFromEN(this,MainLanguageTranslated);
        }

        public void TranslateFromComponent()
        {
            string mainText = "";
            if (TryGetComponent<TMP_Text>(out TMP_Text tmpCtext))
            {
                mainText = tmpCtext.text;
            }
            else if (TryGetComponent<Text>(out Text uiCtext))
            {
                mainText = uiCtext.text;
            }
            _text.TranslateFromString(this, mainText, MainLanguageTranslated);
        }

        public bool HasDifferentComponentText()
        {
            string componentText = "";
            if (TryGetComponent<TMP_Text>(out TMP_Text tmpCtext))
            {
                componentText = tmpCtext.text;
            }
            else if (TryGetComponent<Text>(out Text uiCtext))
            {
                componentText = uiCtext.text;
            }

            return componentText != _text.GetTranslation("en") && componentText != _text.GetTranslation("ru");
        }

        public void MainLanguageTranslated()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                string newText = _text.GetTranslation("en") ?? _text.GetTranslation("ru");
                if (TryGetComponent<TMP_Text>(out TMP_Text tmpCtext))
                {
                    tmpCtext.text = newText;
                    EditorUtility.SetDirty(tmpCtext);
                }
                else if (TryGetComponent<Text>(out Text uiCtext))
                {
                    uiCtext.text = newText;
                    EditorUtility.SetDirty(uiCtext);
                }
                EditorUtility.SetDirty(this);
            }
#endif
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(TextLanguage))]
    public class TextLanguageEditor : Editor
    {
        TextLanguage myTarget;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            myTarget = (TextLanguage)target;

            /*if (myTarget.HasDifferentComponentText())
            {
                if (GUILayout.Button("Translate from COMPONENT"))
                {
                    myTarget.TranslateFromComponent();
                }
            }

            if (!string.IsNullOrEmpty(myTarget._text.GetTranslation("ru")))
            {
                if (GUILayout.Button("Translate from RU"))
                {
                    myTarget.TranslateFromRU();
                }
            }
            if (!string.IsNullOrEmpty(myTarget._text.GetTranslation("en")))
            {
                if (GUILayout.Button("Translate from EN"))
                {
                    myTarget.TranslateFromEN();
                }
            }*/
        }
    }
#endif
}
