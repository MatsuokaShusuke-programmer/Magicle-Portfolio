using UnityEngine;

public class SoundManager:PersistentSingleton<SoundManager>
{
    [System.Serializable]
    struct AudioInfo
    {
        public AudioClip audioClip;
        public float volume;
    }

    //[SerializeField] AudioInfo[] _bgmAudioInfo;
    [SerializeField] AudioInfo[] _seAudioInfo;

    //[SerializeField] AudioSource _bgmAudioSource;
    [SerializeField] AudioSource _seAudioSource;

    //[Header("BGM")]
    //public int titleBGMIndex = 0;
    //public int gameBGMIndex = 1;

    //[Header("SE")]

    /// <summary>
    /// BGMçƒê∂
    /// </summary>
    //public void PlayBGM(int i) {
    //    _bgmAudioSource.clip=_bgmAudioInfo[i].audioClip;
    //    _bgmAudioSource.volume=_bgmAudioInfo[i].volume;
    //    _bgmAudioSource.Play();
    //}

    /// <summary>
    /// SEçƒê∂
    /// </summary>
    public void PlayOneShotSE(int i)
    {
        _seAudioSource.PlayOneShot(_seAudioInfo[i].audioClip,_seAudioInfo[i].volume);
    }
}