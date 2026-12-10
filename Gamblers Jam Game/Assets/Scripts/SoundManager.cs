using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Pool;

[AutoStaticsCleanup]
public partial class SoundManager : MonoBehaviour
{
    public static SoundManager instance { get; private set; }

    [Header("Pooling")]
    [SerializeField] private AudioSource audioSourceReference;
    [SerializeField] private int minPoolSize = 10;
    [SerializeField] private int maxPoolSize = 50;


    private IObjectPool<AudioSource> audioSourcePool;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }


        audioSourcePool = new ObjectPool<AudioSource>(CreateAudioSource, OnGetAudioSource, OnReleaseAudioSource, OnAudioSourceDestroy, true, minPoolSize, maxPoolSize);
    }

    public void PlaySound(AudioClip audioClip, Vector3 pos, float volume = 1f, float pitch = 1f)
    {
        AudioSource audioSource = audioSourcePool.Get();
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.transform.position = pos;

        float clipLength = audioClip.length;

        audioSource.Play();
        StartCoroutine(ReleaseToPool(audioSource, clipLength));
    }

    public void PlaySound(AudioClip[] audioClips, Vector3 pos, float volume = 1f, float pitch = 1f)
    {
        PlaySound(audioClips[Random.Range(0, audioClips.Length)], pos, volume, pitch);
    }

    private IEnumerator ReleaseToPool(AudioSource source, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        audioSourcePool.Release(source);
    }


    private AudioSource CreateAudioSource()
    {
        AudioSource newAudioSource = Instantiate(audioSourceReference, transform);
        newAudioSource.playOnAwake = false;
        newAudioSource.loop = false;
        newAudioSource.gameObject.SetActive(false);
        return newAudioSource;
    }

    private void OnGetAudioSource(AudioSource source)
    {
        source.gameObject.SetActive(true);
    }

    private void OnReleaseAudioSource(AudioSource source)
    {
        source.volume = 1f;
        source.pitch = 1f;
        source.Stop();
        source.gameObject.SetActive(false);
    }

    private void OnAudioSourceDestroy(AudioSource source)
    {
        if (source == null) return;
        Destroy(source.gameObject);
    }
}