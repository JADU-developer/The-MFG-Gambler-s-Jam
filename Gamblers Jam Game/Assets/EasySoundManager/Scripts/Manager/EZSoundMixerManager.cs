using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class EZSoundMixerManager : MonoBehaviour
{
    private const string MASTER_VOLUME_PARAMETER = "MasterVolume";
    private const string SFX_VOLUME_PARAMETER = "SFXVolume";
    private const string MUSIC_VOLUME_PARAMETER = "MusicVolume";

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _MasterSlider;
    [SerializeField] private Slider _MusicSlider;
    [SerializeField] private Slider _SFXSlider;

    void Awake()
    {
        if (_MasterSlider != null)
        {
            _MasterSlider.minValue = 0.0001f;
            _MasterSlider.maxValue = 1f;

            _MasterSlider.onValueChanged.AddListener(HandleMasterVolumeChange);
        }
        if (_SFXSlider != null)
        {
            _SFXSlider.minValue = 0.0001f;
            _SFXSlider.maxValue = 1f;

            _SFXSlider.onValueChanged.AddListener(HandleSFXVolumeChange);
        }

        if (_MusicSlider != null)
        {
            _MusicSlider.minValue = 0.0001f;
            _MusicSlider.maxValue = 1f;

            _MusicSlider.onValueChanged.AddListener(HandleMusicVolumeChange);
        }
    }

    private void Start()
    {
        Load();
    }

    private void Load()
    {
        float MasterValue = PlayerPrefs.GetFloat(MASTER_VOLUME_PARAMETER , 1f);
        float SFXValue = PlayerPrefs.GetFloat(SFX_VOLUME_PARAMETER , 1f);
        float MusicValue = PlayerPrefs.GetFloat(MUSIC_VOLUME_PARAMETER , 1f);

        if (_MasterSlider != null) _MasterSlider.value = MasterValue;
        if(_SFXSlider != null) _SFXSlider.value = SFXValue;
        if (_MusicSlider != null) _MusicSlider.value = MusicValue;

        HandleMasterVolumeChange(MasterValue);
        HandleSFXVolumeChange(SFXValue);
        HandleMusicVolumeChange(MusicValue);
    }


    private void HandleMasterVolumeChange(float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        _audioMixer.SetFloat(MASTER_VOLUME_PARAMETER, dB);

        PlayerPrefs.SetFloat(MASTER_VOLUME_PARAMETER , value); // you can change this with your save manager
    }

    private void HandleSFXVolumeChange(float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        _audioMixer.SetFloat(SFX_VOLUME_PARAMETER, dB);

        PlayerPrefs.SetFloat(SFX_VOLUME_PARAMETER , value); // you can change this with your save manager
    }

    private void HandleMusicVolumeChange(float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        _audioMixer.SetFloat(MUSIC_VOLUME_PARAMETER, dB);

        PlayerPrefs.SetFloat(MUSIC_VOLUME_PARAMETER , value); // you can change this with your save manager
    }

    void OnDestroy()
    {
        _MasterSlider.onValueChanged.RemoveListener(HandleMasterVolumeChange);
        _SFXSlider.onValueChanged.RemoveListener(HandleSFXVolumeChange);
    }
}
