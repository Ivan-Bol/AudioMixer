using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeChanger : MonoBehaviour
{
    private const float DecibelsVolume = 20;

    [SerializeField] private AudioMixerGroup _mixer;
    [SerializeField] private SoundToggle _toggle;
    [SerializeField] private Slider _slider;
    [SerializeField] private string _parameterName;

    private void OnEnable()
    {
        _toggle.ToggleIncluded += ChangeVolume;
        _toggle.SoundMuted += MuteSound;
    }

    private void OnDisable()
    {
        _toggle.ToggleIncluded -= ChangeVolume;
        _toggle.SoundMuted -= MuteSound;
    }

    private void Start()
    {
        ChangeVolume();
    }

    public void ChangeVolume()
    {
        if (_toggle.IsMute == false)
            _mixer.audioMixer.SetFloat(_parameterName, Mathf.Log10(_slider.value) * DecibelsVolume);
    }

    private void MuteSound()
    {
        if(_toggle.IsMute)
            _mixer.audioMixer.SetFloat(_parameterName, Mathf.Log10(_slider.minValue) * DecibelsVolume);
    }
}