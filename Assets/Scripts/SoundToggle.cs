using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundToggle : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _mixer;
    [SerializeField] private Toggle _toggle;
    [SerializeField] private string _parameterName;

    public bool IsMute { get; private set; }

    public event Action ToggleIncluded;
    public event Action SoundMuted;

    private void Start()
    {
        TryMuteSound();
    }

    public void TryMuteSound()
    {
        if (_toggle.isOn)
        {
            IsMute = false;
            ToggleIncluded?.Invoke();
        }
        else
        {
            IsMute = true;
            SoundMuted?.Invoke();
        }
    }
}