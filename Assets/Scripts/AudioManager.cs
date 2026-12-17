using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string musicVolumeParameter = "MusicVolume";
    [SerializeField] private string sfxVolumeParameter = "SFXVolume";
    [SerializeField] private string distortionParameter = "DistortionMix";

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip buttonClip;
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip impactClip;
    [SerializeField] private AudioClip enemyDeathClip;

    private Coroutine distortionRoutine;
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SFXVolume";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ApplySavedVolumes();
    }

    public void PlayButton() => PlaySfx(buttonClip);
    public void PlayShot() => PlaySfx(shotClip);
    public void PlayImpact() => PlaySfx(impactClip);
    public void PlayEnemyDeath()
    {
        if (enemyDeathClip != null && sfxSource != null)
            sfxSource.PlayOneShot(enemyDeathClip, 0.3f);
    }
    private void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        SetMixerVolume(musicVolumeParameter, value);
    }

    public void SetSfxVolume(float value)
    {
        PlayerPrefs.SetFloat(SfxKey, value);
        SetMixerVolume(sfxVolumeParameter, value);
    }

    private void SetMixerVolume(string parameter, float sliderValue)
    {
        if (mixer == null) return;
        float db = sliderValue <= 0.0001f ? -80f : Mathf.Log10(sliderValue) * 20f;
        mixer.SetFloat(parameter, db);
        PlayerPrefs.Save();
    }

    private void ApplySavedVolumes()
    {
        float music = PlayerPrefs.GetFloat(MusicKey, 0.8f);
        float sfx = PlayerPrefs.GetFloat(SfxKey, 0.8f);
        SetMixerVolume(musicVolumeParameter, music);
        SetMixerVolume(sfxVolumeParameter, sfx);
    }

    public float GetMusicVolume() => PlayerPrefs.GetFloat(MusicKey, 0.8f);
    public float GetSfxVolume() => PlayerPrefs.GetFloat(SfxKey, 0.8f);

    public void TriggerMusicDistortion()
    {
        if (mixer == null) return;
        if (distortionRoutine != null) StopCoroutine(distortionRoutine);
        distortionRoutine = StartCoroutine(DistortionPulse());
    }

    private IEnumerator DistortionPulse()
    {
        mixer.SetFloat(distortionParameter, 0.65f);
        yield return new WaitForSecondsRealtime(0.4f);
        mixer.SetFloat(distortionParameter, 0f);
        distortionRoutine = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        Instance = null;
    }
}
