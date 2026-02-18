using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using KreizTranslation;
#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
public class TranslatableString
{
    [SerializeField]
    public string baseText = "";

    [SerializeField]
    private List<TranslationEntry> translationsList = new List<TranslationEntry>();

    [SerializeField]
    private int languageCount = 0;

    private Dictionary<string, string> translationsDict = new Dictionary<string, string>();
    private string translatedFromHash = "";
    private string sourceLanguageCode = "";

    // Flag to check if translations have been loaded
    private bool translationsLoaded = false;
    public bool HasAnyTranslations()
    {
        foreach (var entry in translationsList)
        {
            if (!string.IsNullOrEmpty(entry.text))
            {
                return true;
            }
        }
        return false;
    }

    public void LoadTranslations()
    {
        var languageCollection = Resources.Load<LanguageCollectionSO>("Languages");
        if (languageCollection == null)
        {
            Debug.LogError("LanguageCollectionSO not found in Resources");
            return;
        }

        // Initialize dictionary with existing translations
        translationsDict.Clear();
        foreach (var entry in translationsList)
        {
            translationsDict[entry.languageCode] = entry.text;
        }

        bool updated = false;

        // Ensure all languages from LanguageCollectionSO are in the list
        foreach (var code in languageCollection.languagesCodes)
        {
            if (!translationsDict.ContainsKey(code))
            {
                translationsDict[code] = "";
                translationsList.Add(new TranslationEntry { languageCode = code, text = "" });
                updated = true;
            }
        }

        // Remove languages that are no longer in LanguageCollectionSO
        for (int i = translationsList.Count - 1; i >= 0; i--)
        {
            if (!languageCollection.languagesCodes.Contains(translationsList[i].languageCode))
            {
                translationsDict.Remove(translationsList[i].languageCode);
                translationsList.RemoveAt(i);
                updated = true;
            }
        }

        if (updated)
        {
#if UNITY_EDITOR
            // Mark the serialized object as dirty to save changes
            // Note: Cannot use EditorUtility.SetDirty(this) because TranslatableString is not a UnityEngine.Object
#endif
        }
    }

    private void EnsureTranslationsLoaded()
    {
        if (!translationsLoaded)
        {
            LoadTranslations();
        }
    }

    public string GetString()
    {
        EnsureTranslationsLoaded();

        string langCode = LanguageManager.GetLanguage();

        if (translationsDict.TryGetValue(langCode, out var translation) && !string.IsNullOrEmpty(translation))
        {
            return translation;
        }

        Debug.LogWarning("No translation found for language code: " + langCode + ", using default text.");
        return GetDefaultText() ?? "";
    }

    public void TranslateFromString(MonoBehaviour owner, string sourceText, UnityAction callback = null)
    {
        sourceLanguageCode = "--";
        EnsureTranslationsLoaded();

        baseText = sourceText;

        TranslateAllFromSource(sourceText, owner, callback);
    }

    public void TranslateFromRU(MonoBehaviour owner, UnityAction callback = null)
    {
        EnsureTranslationsLoaded();

        string sourceText = GetTranslation("ru") ?? GetDefaultText();
        sourceLanguageCode = "ru";

        TranslateAllFromSource(sourceText, owner, callback);
    }

    public void TranslateFromEN(MonoBehaviour owner, UnityAction callback = null)
    {
        EnsureTranslationsLoaded();

        string sourceText = GetTranslation("en") ?? GetDefaultText();
        sourceLanguageCode = "en";

        TranslateAllFromSource(sourceText, owner, callback);
    }

    private string GetDefaultText()
    {
        return GetTranslation("en") ?? GetTranslation("ru");
    }

    private void TranslateAllFromSource(string sourceText, MonoBehaviour owner, UnityAction callback = null)
    {
        if (string.IsNullOrEmpty(sourceText))
        {
            Debug.LogError("Source text is empty. Cannot translate.");
            return;
        }

        if (AlreadyTranslated(sourceText))
        {
            Debug.Log("Already translated from this source text.");
            return;
        }

        var languageCollection = Resources.Load<LanguageCollectionSO>("Languages");
        if (languageCollection == null)
        {
            Debug.LogError("LanguageCollectionSO not found in Resources");
            return;
        }

        foreach (var langCode in languageCollection.languagesCodes)
        {
            if (langCode == sourceLanguageCode)
            {
                SetTranslation(langCode, sourceText);
                continue;
            }
#if UNITY_EDITOR
            EditorTranslateHelper.Translate(sourceText, langCode, translation =>
            {
                SetTranslation(langCode, translation);
                if(owner) EditorUtility.SetDirty(owner); // Mark the owner as dirty
                callback?.Invoke();
            });
#endif

        }

        translatedFromHash = GetCurHash(sourceText);
    }

    private string GetCurHash(string text)
    {
        return Hash128.Compute(text).ToString() + "_" + translationsList.Count;
    }

    private void SetTranslation(string langCode, string translation)
    {
        if (translationsDict.ContainsKey(langCode))
        {
            translationsDict[langCode] = translation;
            // Update translationsList for serialization
            var entry = translationsList.Find(e => e.languageCode == langCode);
            if (entry != null)
            {
                entry.text = translation;
            }
            else
            {
                translationsList.Add(new TranslationEntry { languageCode = langCode, text = translation });
            }
        }
    }

    public string GetTranslation(string langCode)
    {
        EnsureTranslationsLoaded();

        if (translationsDict.TryGetValue(langCode, out var translation))
        {
            return translation;
        }
        return null;
    }

    private bool AlreadyTranslated(string sourceText)
    {
        return translatedFromHash == GetCurHash(sourceText);
    }

    private string DetectLanguage(string text)
    {
        // Implement language detection if needed
        return null;
    }

    [Serializable]
    public class TranslationEntry
    {
        public string languageCode;
        [TextArea]
        public string text;
    }
}
