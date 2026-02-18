using System.Collections;
using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class DelayCall : MonoBehaviour
{
    private static DelayCall instance;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public static void StartDelayCall(float waitTime, UnityAction action)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            // In Editor mode (not playing), use EditorApplication.delayCall
            DelayInEditor(waitTime, action);
            return;
        }
#endif

        if (instance == null)
        {
            GameObject newGO = new GameObject("DelayCall");
            instance = newGO.AddComponent<DelayCall>();
            DontDestroyOnLoad(newGO);
        }
        instance.StartCoroutine(instance.Waiting(waitTime, action));
        return;
    }

    private IEnumerator Waiting(float waitTime, UnityAction action)
    {
        yield return new WaitForSecondsRealtime(waitTime);
        action?.Invoke();
    }

#if UNITY_EDITOR
    private static void DelayInEditor(float waitTime, UnityAction action)
    {
        double startTime = EditorApplication.timeSinceStartup;
        if(waitTime>120f)
        {
            Debug.Log("Cannot wait for longer then 2 mins");
            waitTime = 120f;
        }

        // Callback to check elapsed time
        EditorApplication.CallbackFunction callback = null;
        callback = () =>
        {
            double elapsedTime = EditorApplication.timeSinceStartup - startTime;
            if (elapsedTime >= waitTime)
            {
                EditorApplication.update -= callback;
                action?.Invoke();
            }
        };

        // Add the callback to the update loop
        EditorApplication.update += callback;
    }
#endif
}
