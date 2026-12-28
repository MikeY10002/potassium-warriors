using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;

// One per source. Keep the local clips and Addressables handles independently owned.
internal sealed class Soundtrack
{
    private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
    {
        ["dc68efe0a553e7543affe801630cd9ea"] = "BananaMenu",
        ["187fd8f6b9d6d394da4459191473070b"] = "Zolash",
        ["2ec4d4b1b3899604993e2cf96e79b919"] = "cyberpunk",
        ["c857915c3c87fbb41a9b59cada4eb166"] = "Cheeki breeki dawke",
        ["e3d6ee66b6cc6e543be592d9a8f4a1b0"] = "Banana_man_BGM_",
        ["1917fbd08943951488825b150f3f920b"] = "Speed way",
        ["027dfb745f7e2d242810cccb6207da4a"] = "3rd",
        ["5497c810ffec99f4a8452b33740476dc"] = "test music",
        ["28b683aa31167404ab811915dc227d53"] = "Ready to die",
        ["f0d1c816287483f4fa879fb4b942a688"] = "bite me",
        ["929ee1e8854ff8f4684933c5cd0d0cf4"] = "banana shooter"
    };

    private static readonly string[] Extensions = { ".wav", ".ogg", ".mp3" };
    private AsyncOperationHandle<AudioClip> _handle;
    private UnityWebRequest _request;
    private AudioClip _local;
    private int _generation;

    private static string Find(AssetReference track)
    {
        if (!Names.TryGetValue(track.AssetGUID, out var name)) return null;
        var folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Music");
        foreach (var extension in Extensions)
        {
            var path = Path.Combine(folder, name + extension);
            if (File.Exists(path)) return path;
        }
        return null;
    }

    // Prefer a supplied track over a silent slot when only part of a playlist is installed.
    public static int SelectTrack(AssetReference[] tracks, int start, int step)
    {
        for (int i = 0; i < tracks.Length; i++)
        {
            int index = (start + i * step + tracks.Length) % tracks.Length;
            if (Find(tracks[index]) != null) return index;
        }
        return start;
    }

    public IEnumerator Load(AssetReference track, Action<AudioClip> play)
    {
        int generation = _generation;
        var path = Find(track);
        if (path != null)
        {
            var type = Path.GetExtension(path) switch
            {
                ".wav" => AudioType.WAV,
                ".ogg" => AudioType.OGGVORBIS,
                _ => AudioType.MPEG
            };
            _request = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, type);
            yield return _request.SendWebRequest();
            if (generation != _generation) yield break;
            if (_request.result == UnityWebRequest.Result.Success)
            {
                _local = DownloadHandlerAudioClip.GetContent(_request);
            }
            _request.Dispose();
            _request = null;
            if (_local && _local.loadState != AudioDataLoadState.Failed && _local.samples > 0)
            {
                _local.name = Names[track.AssetGUID];
                play(_local);
                yield break;
            }
            Debug.LogWarning($"Could not decode {path}. Using the bundled clip.");
        }

        _handle = Addressables.LoadAssetAsync<AudioClip>(track);
        yield return _handle;
        if (generation == _generation && _handle.Status == AsyncOperationStatus.Succeeded)
        {
            play(_handle.Result);
        }
    }

    public void Release()
    {
        _generation++;
        _request?.Dispose();
        _request = null;
        if (_local) UnityEngine.Object.Destroy(_local);
        _local = null;
        if (_handle.IsValid()) Addressables.Release(_handle);
        _handle = default;
    }
}
