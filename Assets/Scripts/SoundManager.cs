using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] List<AudioClip> _seClips = new List<AudioClip>();
    [SerializeField] List<AudioClip> _bgmClips = new List<AudioClip>();

    private AudioSource _bgmSources; //BGM用オーディオソース

    //　シーン跨ぎ用
    public static SoundManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else { Destroy(gameObject); }

        //　BGMオーディオソースを追加
        if (_bgmSources == null) { _bgmSources = this.gameObject.AddComponent<AudioSource>(); }
    }

    //　SEを鳴らす(SEの種類, ボリューム0~1)
    public void SE(int select, float volume)
    {
        AudioSource _seSource = this.gameObject.AddComponent<AudioSource>(); //SEオーディオソースを追加
        _seSource.volume = volume; //ボリューム設定

        _seSource.PlayOneShot(_seClips[select]); //SE鳴らす
        Destroy(_seSource, _seClips[select].length); //SEオーディオソースを削除
    }

    // BGMを流す(BGMの種類, ボリューム0~1)
    public void BGM(int select, float volume)
    {
        _bgmSources.loop = true; //ループにする
        _bgmSources.volume = volume; //ボリューム設定

        _bgmSources.clip = _bgmClips[select];
        _bgmSources.Play(); //BGM引数のやつ鳴らす
    }
}