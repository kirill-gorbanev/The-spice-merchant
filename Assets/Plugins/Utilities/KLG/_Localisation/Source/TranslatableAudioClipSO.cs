using UnityEngine;
using System.Collections.Generic;
using System;
using KreizTranslation;


#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "TranslatableAudioClip", menuName = "Translations/TranslatableAudioClip", order = 0)]
public class TranslatableAudioClipSO : ScriptableObject
{
    public void Play2DClipAtPosition(Vector3 pos)
    {
        AudioClip audioClip = GetAudioClip();
       // if (audioClip)
           // SimpleSFX.PlayClip(audioClip, pos, 1f, 0f);
    }

    [SerializeField] private AudioClip defaultClip;

    [SerializeField]
    private List<AudioClipEntry> audioClipsList = new List<AudioClipEntry>();

    // We'll keep a runtime dictionary for quick lookups.
    private Dictionary<string, AudioClip> audioClipsDict = new Dictionary<string, AudioClip>();

    // A flag to ensure we load/sync only once unless changes occur.
    private bool clipsLoaded = false;

    /// <summary>
    /// Returns an AudioClip for the current language. 
    /// Falls back to defaultClip if the specific language clip is null or unavailable.
    /// </summary>
    public AudioClip GetAudioClip()
    {
        EnsureClipsLoaded();

        string langCode = LanguageManager.GetLanguage();
        if (audioClipsDict.TryGetValue(langCode, out var clip) && clip != null)
        {
            return clip;
        }

        // If no valid language clip is found, return the default
        return defaultClip;
    }

    /// <summary>
    /// Called any time we need to ensure the internal dictionary is up to date 
    /// (similar to your TranslatableString.LoadTranslations()).
    /// </summary>
    public void LoadClips()
    {
        // Attempt to locate your LanguageCollectionSO in Resources
        var languageCollection = Resources.Load<LanguageCollectionSO>("Languages");
        if (languageCollection == null)
        {
            Debug.LogError("LanguageCollectionSO not found in Resources.");
            return;
        }

        // 1) Clear and populate the dictionary from the existing list
        audioClipsDict.Clear();
        foreach (var entry in audioClipsList)
        {
            audioClipsDict[entry.languageCode] = entry.clip;
        }

        bool updated = false;

        // 2) Ensure all languages in your LanguageCollectionSO exist in the list
        foreach (var code in languageCollection.languagesCodes)
        {
            if (!audioClipsDict.ContainsKey(code))
            {
                // Add an empty entry for missing languages
                audioClipsDict[code] = null;
                audioClipsList.Add(new AudioClipEntry { languageCode = code, clip = null });
                updated = true;
            }
        }

        // 3) Remove any that no longer exist in LanguageCollectionSO
        for (int i = audioClipsList.Count - 1; i >= 0; i--)
        {
            if (!languageCollection.languagesCodes.Contains(audioClipsList[i].languageCode))
            {
                audioClipsDict.Remove(audioClipsList[i].languageCode);
                audioClipsList.RemoveAt(i);
                updated = true;
            }
        }

        // 4) Mark dirty if we made any list changes in the Editor
#if UNITY_EDITOR
        if (updated)
        {
            EditorUtility.SetDirty(this);
        }
#endif
    }

    /// <summary>
    /// Simple guard method to load/sync the dictionary once.
    /// </summary>
    private void EnsureClipsLoaded()
    {
        if (!clipsLoaded)
        {
            LoadClips();
            clipsLoaded = true;
        }
    }

    /// <summary>
    /// Keep a check if we do any modifications via Inspector:
    /// automatically keeps the dictionary and list in sync when changed.
    /// </summary>
#if UNITY_EDITOR
    private void OnValidate()
    {
        clipsLoaded = false;
        LoadClips();
    }
#endif

    [Serializable]
    public class AudioClipEntry
    {
        public string languageCode;
        public AudioClip clip;
    }
}
#if UNITY_EDITOR

[CustomEditor(typeof(TranslatableAudioClipSO))]
public class TranslatableAudioClipSOEditor : Editor
{
    // Cache a reference to the target
    private TranslatableAudioClipSO audioClipSO;

    // Serialized properties
    private SerializedProperty defaultClipProp;
    private SerializedProperty audioClipsListProp;

    private void OnEnable()
    {
        audioClipSO = (TranslatableAudioClipSO)target;
        defaultClipProp = serializedObject.FindProperty("defaultClip");
        audioClipsListProp = serializedObject.FindProperty("audioClipsList");
    }

    public override void OnInspectorGUI()
    {
        // Update the serialized object so the editor knows about changes
        serializedObject.Update();

        // Draw the defaultClip at the top
        EditorGUILayout.PropertyField(defaultClipProp, new GUIContent("Default Clip"));

        EditorGUILayout.Space();

        // A button to sync the audioClipsList with the LanguageCollectionSO
        if (GUILayout.Button("Load/Sync All Languages"))
        {
            audioClipSO.LoadClips();
            // Mark dirty so changes are saved
            EditorUtility.SetDirty(audioClipSO);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Audio Clips by Language", EditorStyles.boldLabel);

        // Draw the array of AudioClipEntry
        // This will let you manually add or remove entries if you want
        EditorGUILayout.PropertyField(audioClipsListProp, new GUIContent("Audio Clips"), true);

        // Apply changes back to the object
        serializedObject.ApplyModifiedProperties();
    }
}
#endif
