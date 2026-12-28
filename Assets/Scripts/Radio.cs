using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Components;

public class Radio : MonoBehaviour
{
    public CanvasGroup group;

    private float desiredAlpha;

    public LocalizeStringEvent playingText;

    private void Awake()
    {
        @group = GetComponentInChildren<CanvasGroup>();
        source = GetComponent<AudioSource>();

        playingText.StringReference.Arguments = new List<object>() { "None" };

        PlayMusic();
    }

    private void OnDestroy()
    {
        Release();
    }

    private void Update()
    {
        @group.alpha = Mathf.Lerp(@group.alpha, desiredAlpha, Time.deltaTime * 15f);
    }

    private AudioSource source;

    public void Show()
    {
        CancelInvoke(nameof(Close));
        desiredAlpha = 1f;
        Invoke(nameof(Close), 0.3f);
    }

    public void ChangePlayState()
    {
        if (source.isPlaying) source.Pause();
        else source.Play();

        playingText.SetEntry(source.isPlaying ? "playing" : "pausing");
        playingText.RefreshString();
    }

    [SerializeField] private AssetReference[] musicAssets;

    private readonly Soundtrack _soundtrack = new Soundtrack();

    private int _currentIndex = 0;

    public void NextSong(int index)
    {
        _currentIndex += index;
        if (_currentIndex >= musicAssets.Length) _currentIndex = 0;
        else if (_currentIndex < 0) _currentIndex = musicAssets.Length - 1;

        PlayMusic(index < 0 ? -1 : 1);
    }

    void PlayMusic(int step = 1)
    {
        Release();
        _currentIndex = Soundtrack.SelectTrack(musicAssets, _currentIndex, step);
        StartCoroutine(_soundtrack.Load(musicAssets[_currentIndex], clip =>
        {
            source.clip = clip;
            playingText.SetEntry("playing");
            playingText.StringReference.Arguments[0] = clip.name;
            playingText.RefreshString();
            source.Play();
        }));
    }

    void Release()
    {
        if (source)
        {
            source.Stop();
            source.clip = null;
        }
        _soundtrack.Release();
    }

    void Close()
    {
        desiredAlpha = 0f;
    }
}
