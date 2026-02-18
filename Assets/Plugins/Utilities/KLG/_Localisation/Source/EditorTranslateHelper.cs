using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Events;

public class EditorTranslateHelper : MonoBehaviour
{
    public static GameObject Translate(string sourceText, string targetLang, UnityAction<string> callBack, UnityAction extracallBack = null)
    {
        GameObject newGO = new GameObject();
        //Debug.Log("ST:" + sourceText);
        newGO.transform.name = "T--"+sourceText.Substring(0,Mathf.Min(5, sourceText.Length-1));
        EditorTranslateHelper dc = newGO.AddComponent<EditorTranslateHelper>();
        dc.StartCoroutine(dc.Translation(sourceText, targetLang, callBack, extracallBack));
        return newGO;
    }
    public IEnumerator Translation(string sourceText, string targetLang, UnityAction<string> callBack, UnityAction extracallBack = null)
    {
        //sourceText = sourceText.Replace('!', '|');
        sourceText = sourceText.Replace("\n\r", "*%*");
        sourceText = sourceText.Replace("\r\n", "*%*");
        sourceText = sourceText.Replace("\n", "*%*");
        sourceText = sourceText.Replace("\r", "*$*");
        string sourceLang = "auto";
        // Construct the url using our variables and googles api.
        string url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl="
            + sourceLang + "&tl=" + targetLang + "&dt=t&q=" + WWW.EscapeURL(sourceText);

        WWW www = new WWW(url);
        yield return www;
        if (www.isDone)
        {
            //Debug.Log("Got ans");
            if (string.IsNullOrEmpty(www.error))
            {
                string translatedString = www.text;
                translatedString = translatedString.Replace("*%*", "\n");
                translatedString = translatedString.Replace("*$*", "\r");
                //Debug.Log(targetLang + "Text was::::" + sourceText + " \n Transalted::::" + translatedString);

                translatedString = translatedString.Substring(4);

                callBack.Invoke(FixStringNew(translatedString));
                extracallBack?.Invoke();
#if UNITY_EDITOR
                EditorUtility.SetDirty(this);
#endif
            }
            else
            {
                Debug.Log("ERROR:" + www.error);
                Debug.LogError("ERROR:" + www.error);
            }
        }
#if UNITY_EDITOR
        if (!Application.isPlaying)
            DestroyImmediate(gameObject);
        else
            Destroy(gameObject);
#else
            Destroy(gameObject);
#endif
    }
    string FixStringNew(string strToFix)
    {
        string[] translaters = strToFix.Split("\",\"");
        string retStr = "";
        for(int i=0; i< translaters.Length-1; i++)
        {
            if(translaters[i].Contains("\"]]]],[\""))
            {
                string[] translaters2 = translaters[i].Split("\"]]]],[\"");
                //Debug.Log(translaters[i] + "Split into peaces:" + translaters2.Length);
                if (translaters2.Length == 1)
                {
                    //retStr += translaters[i];
                }
                else
                {
                    for (int k = 1; k < translaters2.Length; k += 2)
                    {
                        retStr += translaters2[k];
                    }
                }
            }
            else if (!translaters[i].Contains("\",null,null,") && !translaters[i].Contains("\"]],[[\""))
            {
                if (i > 0)
                {
                    retStr = retStr.Substring(0, retStr.Length - 1);
                }
               // retStr += translaters[i];

                retStr += FixString_Tech(translaters[i]);
            }
        }
        return retStr;
    }
    string FixString_Tech(string strToFix)
    {
        string[] translaters = strToFix.Split("\",nul");
        string retStr = "";
        for (int i = 0; i < translaters.Length; i +=2)
        {
            retStr += translaters[i];
        }
        return retStr;
    }
}
