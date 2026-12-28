using System;
using Audio;
using Manager;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

public class MusicManager : MonoBehaviour
{
    public enum MusicType
    {
        None,
        MainMenu,
        WinningMusic
    }

    [Serializable]
    public class MusicBox
    {
        public AssetReference[] mainMenuMusicAsset;
        public AssetReference winningMusicAsset;
        public uint ticksToPlayWin;
    }

    public static MusicManager Instance;

    public AudioMixerGroup master;

    public float volumeMultiplier = 1f;

    private AudioSource _source;

    private readonly Soundtrack _soundtrack = new Soundtrack();

    public MusicType music = MusicType.None;

    private float _desiredVolume = 0;

    private bool _playing = false;

    [SerializeField] private MusicBox[] musicBoxes;

    public uint TicksToPlayWin => musicBoxes[InventoryManager.Instance.cosmeticIndex.musicBoxIndex].ticksToPlayWin;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            _source = gameObject.AddComponent<AudioSource>();

            _source.outputAudioMixerGroup = master;
            _source.clip = null;
            _source.loop = true;
            _source.volume = _desiredVolume;

            _source.playOnAwake = true;
        }
    }

    private void Update()
    {
        _source.volume = _playing ? Mathf.Lerp(_source.volume, _desiredVolume * volumeMultiplier, Time.deltaTime) : Mathf.Lerp(_source.volume, 0, Time.deltaTime);
    }

    public void ChangeMusic(MusicType type)
    {
        music = type;

        Stop();

        if (type == MusicType.None) return;
        var musicBox = musicBoxes[InventoryManager.Instance.cosmeticIndex.musicBoxIndex];
        var track = musicBox.winningMusicAsset;
        if (type == MusicType.MainMenu)
        {
            var menu = musicBox.mainMenuMusicAsset;
            track = menu[Soundtrack.SelectTrack(menu, Random.Range(0, menu.Length), 1)];
            AudioSpectrum.Running = true;
        }

        StartCoroutine(_soundtrack.Load(track, clip =>
        {
            _source.clip = clip;
            _desiredVolume = 1f;
            if (type == MusicType.MainMenu)
            {
                _source.PlayDelayed(1f);
                Invoke(nameof(Play), 1f);
            }
            else
            {
                _source.Play();
                Play();
            }
        }));
    }

    private void OnDestroy()
    {
        _soundtrack.Release();
    }

    private void Stop()
    {
        CancelInvoke(nameof(Play));
        _playing = false;
        _source.Stop();
        _source.clip = null;
        _soundtrack.Release();
        _desiredVolume = 0;
        AudioSpectrum.Running = false;
    }

    private void Play()
    {
        _playing = true;
    }
}
