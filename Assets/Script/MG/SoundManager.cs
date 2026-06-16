using System.Collections.Generic;
using UnityEngine;


public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;

    [SerializeField] private AudioSource Stage;
    [SerializeField] private AudioSource Endings;

    [SerializeField] private AudioClip[] seClips;
    private Dictionary<string, AudioClip> seDictionary;
    private Dictionary<string, float> seLastPlayTime; // 最後に再生した時間を記録

    [SerializeField] private float sePlayInterval = 0.1f; // 0.1秒以内の重複再生を防ぐ

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        seDictionary = new Dictionary<string, AudioClip>();
        seLastPlayTime = new Dictionary<string, float>();

        foreach (var clip in seClips)
        {
            if (clip != null && !seDictionary.ContainsKey(clip.name))
                seDictionary.Add(clip.name, clip);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlayLoopSE(string clipName)
    {
        if (seDictionary.TryGetValue(clipName, out var clip))
        {
            AudioSource loopSource = gameObject.AddComponent<AudioSource>();
            loopSource.clip = clip;
            loopSource.loop = true;
            loopSource.Play();
        }
        else
        {
            Debug.LogWarning($"ループSE '{clipName}' が見つかりません。");
        }
    }

    public void StopLoopSE(string clipName)
    {
        var sources = GetComponents<AudioSource>();
        foreach (var source in sources)
        {
            if (source.clip != null && source.clip.name == clipName)
            {
                source.Stop();
                Destroy(source);
                break;
            }
        }
    }

    public void PlaySFX(string clipName)
    {
        if (!seDictionary.TryGetValue(clipName, out var clip))
        {
            Debug.LogWarning($"SE '{clipName}' が見つかりません。");
            return;
        }

        // 一定時間内の重複再生を防ぐ
        if (seLastPlayTime.TryGetValue(clipName, out float lastTime))
        {
            if (Time.time - lastTime < sePlayInterval)
                return;
        }

        seLastPlayTime[clipName] = Time.time;
        seSource.PlayOneShot(clip);
    }

    public void Ending()
    {
        Stage.Stop();
        Endings.Play();
    }
}
