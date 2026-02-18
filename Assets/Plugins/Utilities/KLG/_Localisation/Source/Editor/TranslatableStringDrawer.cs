#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Reflection;
using System;

[CustomPropertyDrawer(typeof(TranslatableString))]
public class TranslatableStringDrawer : PropertyDrawer
{
    private bool foldout = true;
    private Dictionary<string, bool> foldoutStates = new Dictionary<string, bool>();


    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        // Get the unique key for this property
        string propertyKey = property.propertyPath;

        // Get the foldout state for this property
        bool foldout = GetFoldoutState(propertyKey);

        // When collapsed, return the height of the foldout header
        if (!foldout)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        // When expanded, calculate the height based on content
        var translatableString = GetTargetObjectOfProperty(property) as TranslatableString;

        float height = EditorGUIUtility.singleLineHeight;

        if (translatableString != null && !translatableString.HasAnyTranslations())
        {
            // Height for Base Text field and Translate button
            height += EditorGUIUtility.singleLineHeight * 2;
        }
        else
        {
            // Height for "Translate from Component" button if applicable
            if (ParentHasTextComponent(property))
            {
                height += EditorGUIUtility.singleLineHeight;
            }

            // Height for translation buttons
            int buttonCount = 0;
            var translationsListProp = property.FindPropertyRelative("translationsList");
            bool hasRU = HasTranslation(translationsListProp, "ru");
            bool hasEN = HasTranslation(translationsListProp, "en");

            if (hasRU)
                buttonCount++;
            if (hasEN)
                buttonCount++;

            height += buttonCount * EditorGUIUtility.singleLineHeight;

            // Height for the translationsList
            height += EditorGUI.GetPropertyHeight(translationsListProp, true);
        }

        MonoBehaviour parentMonoBehaviour = property.serializedObject.targetObject as MonoBehaviour;
        if (parentMonoBehaviour != null)
        {
            if (ParentHasTextComponent(property))
            {
                height += EditorGUIUtility.singleLineHeight;
            }
        }

        return height;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Get the unique key for this property
        string propertyKey = property.propertyPath;

        // Get and set the foldout state for this property
        bool foldout = GetFoldoutState(propertyKey);

        // Draw the foldout
        foldout = EditorGUI.Foldout(
            new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight),
            foldout, label);

        // Save the foldout state
        SetFoldoutState(propertyKey, foldout);

        if (!foldout)
            return;

        var translatableString = GetTargetObjectOfProperty(property) as TranslatableString;

        EditorGUI.indentLevel++;
        float y = position.y + EditorGUIUtility.singleLineHeight;

        // Display "Translate from Component" button if applicable
        MonoBehaviour parentMonoBehaviour = property.serializedObject.targetObject as MonoBehaviour;
        if (parentMonoBehaviour != null)
        {
            if (ParentHasTextComponent(property))
            {
                if (GUI.Button(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Translate from Component"))
                {
                    string componentText = GetTextFromComponent(parentMonoBehaviour);
                    if (!string.IsNullOrEmpty(componentText))
                    {
                        translatableString.TranslateFromString(parentMonoBehaviour, componentText);
                        EditorUtility.SetDirty(property.serializedObject.targetObject);
                        property.serializedObject.Update();
                    }
                    else
                    {
                        Debug.LogWarning("Text component is empty. Cannot translate.");
                    }
                }
                y += EditorGUIUtility.singleLineHeight+2;
            }
        }

        if (translatableString != null && !translatableString.HasAnyTranslations())
        {
            // Display Base Text input field and Translate button

            // Base Text field
            var baseTextProp = property.FindPropertyRelative("baseText");

            baseTextProp.stringValue = EditorGUI.TextField(
                new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight),
                "Base Text", baseTextProp.stringValue);
            y += EditorGUIUtility.singleLineHeight;

            // Translate button
            if (!string.IsNullOrEmpty(baseTextProp.stringValue))
            {
                if (GUI.Button(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Translate"))
                {
                    translatableString.TranslateFromString(parentMonoBehaviour, baseTextProp.stringValue);
                    EditorUtility.SetDirty(property.serializedObject.targetObject);
                    property.serializedObject.Update();
                }
            }
            else
            {
                // Disable the button if base text is empty
                EditorGUI.BeginDisabledGroup(true);
                GUI.Button(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Translate");
                EditorGUI.EndDisabledGroup();
            }
            y += EditorGUIUtility.singleLineHeight;
        }
        else
        {
            // Check for RU and EN translations
            var translationsListProp = property.FindPropertyRelative("translationsList");
            bool hasRU = HasTranslation(translationsListProp, "ru");
            bool hasEN = HasTranslation(translationsListProp, "en");

            // "Translate from RU" button
            if (hasRU)
            {
                if (GUI.Button(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Translate from RU"))
                {
                    translatableString.TranslateFromRU(parentMonoBehaviour);
                    EditorUtility.SetDirty(property.serializedObject.targetObject);
                    property.serializedObject.Update();
                }
                y += EditorGUIUtility.singleLineHeight;
            }

            // "Translate from EN" button
            if (hasEN)
            {
                if (GUI.Button(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Translate from EN"))
                {
                    translatableString.TranslateFromEN(parentMonoBehaviour);
                    EditorUtility.SetDirty(property.serializedObject.targetObject);
                    property.serializedObject.Update();
                }
                y += EditorGUIUtility.singleLineHeight;
            }

            // Draw the translationsList
            var translationsRect = new Rect(position.x, y, position.width, EditorGUI.GetPropertyHeight(translationsListProp, true));
            EditorGUI.PropertyField(translationsRect, translationsListProp, true);
        }

        EditorGUI.indentLevel--;
    }

    // Helper methods...

    private bool HasTranslation(SerializedProperty translationsListProp, string langCode)
    {
        for (int i = 0; i < translationsListProp.arraySize; i++)
        {
            var entryProp = translationsListProp.GetArrayElementAtIndex(i);
            var langCodeProp = entryProp.FindPropertyRelative("languageCode");
            var textProp = entryProp.FindPropertyRelative("text");

            if (langCodeProp.stringValue == langCode && !string.IsNullOrEmpty(textProp.stringValue))
            {
                return true;
            }
        }
        return false;
    }

    private bool ParentHasTextComponent(SerializedProperty property)
    {
        MonoBehaviour parentMonoBehaviour = property.serializedObject.targetObject as MonoBehaviour;
        if (parentMonoBehaviour != null)
        {
            if (parentMonoBehaviour.TryGetComponent<TMP_Text>(out _) || parentMonoBehaviour.TryGetComponent<Text>(out _))
            {
                return true;
            }
        }
        return false;
    }

    private string GetTextFromComponent(MonoBehaviour parentMonoBehaviour)
    {
        if (parentMonoBehaviour.TryGetComponent<TMP_Text>(out TMP_Text tmpText))
        {
            return tmpText.text;
        }
        else if (parentMonoBehaviour.TryGetComponent<Text>(out Text uiText))
        {
            return uiText.text;
        }
        return null;
    }

    // Methods to get the target object from SerializedProperty...

    private object GetTargetObjectOfProperty(SerializedProperty prop)
    {
        if (prop == null)
            return null;

        object obj = prop.serializedObject.targetObject;
        string path = prop.propertyPath.Replace(".Array.data[", "[");
        string[] elements = path.Split('.');
        foreach (var element in elements)
        {
            if (element.Contains("["))
            {
                int index = Convert.ToInt32(element.Substring(element.IndexOf("[")).Replace("[", "").Replace("]", ""));
                string elementName = element.Substring(0, element.IndexOf("["));
                obj = GetValueAt(obj, elementName, index);
            }
            else
            {
                obj = GetFieldValue(obj, element);
            }
        }
        return obj;
    }

    private object GetFieldValue(object source, string name)
    {
        if (source == null)
            return null;
        var type = source.GetType();

        while (type != null)
        {
            var field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
                return field.GetValue(source);

            var prop = type.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop != null)
                return prop.GetValue(source, null);

            type = type.BaseType;
        }
        return null;
    }

    private object GetValueAt(object source, string name, int index)
    {
        var enumerable = GetFieldValue(source, name) as IEnumerable<object>;
        if (enumerable == null)
            return null;

        var enumerator = enumerable.GetEnumerator();
        for (int i = 0; i <= index; i++)
        {
            if (!enumerator.MoveNext())
                return null;
        }
        return enumerator.Current;
    }

    private bool GetFoldoutState(string key)
    {
        if (foldoutStates.TryGetValue(key, out bool state))
        {
            return state;
        }
        else
        {
            foldoutStates[key] = false;
            return false;
        }
    }

    private void SetFoldoutState(string key, bool state)
    {
        foldoutStates[key] = state;
    }
}
#endif
