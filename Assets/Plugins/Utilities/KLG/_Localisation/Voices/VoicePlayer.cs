using UnityEngine;

public class VoicePlayer : MonoBehaviour
{
    static GameObject SFXPrefab;
    static bool inited = false;
    static void CheckPrefabInit()
    {
        if (!inited)
        {
            SFXPrefab = Resources.Load("VoiceFX", typeof(GameObject)) as GameObject;
            inited = true;
        }
    }
    public static void PlayVoice(TranslatableAudioClipSO _clipToPlay, Vector3 pos, float volume = 1f, float spatial2d3d = 0f)
    {
        CheckPrefabInit();
        if (SFXPrefab == null) return;

        GameObject newSFX = Instantiate(SFXPrefab, pos, Quaternion.identity);
        if (newSFX.TryGetComponent(out VoicePlayer voiceSource))
        {
            AudioClip clip = _clipToPlay.GetAudioClip();
            float duration = clip.length;

            voiceSource.Play(_clipToPlay, volume, spatial2d3d);

            Destroy(newSFX, duration);
        }
    }

    public bool PlayOnStart = false;
    public TranslatableAudioClipSO translatableAudioClipSO;
    public AudioSource audioSource;
    private void Start()
    {
        if(PlayOnStart)
        {
            Play();
        }
    }
    public void Play(float volume = 0.5f)
    {
        Play(translatableAudioClipSO, volume);
    }
    public void Play(TranslatableAudioClipSO _clipToPlay, float volume = 0.5f, float spatial2d3d = 0f)
    {
        AudioClip clip = translatableAudioClipSO.GetAudioClip();
        if (clip == null) return;

        if(audioSource==null)
        {
            if(!TryGetComponent(out audioSource))
            {
                return;
            }
        }


        audioSource.Stop();
        audioSource.volume = volume;
        audioSource.spatialBlend = spatial2d3d;
        audioSource.clip = clip;
        audioSource.Play();
    }
    public void Stop()
    {
        audioSource.Stop();
    }
}
