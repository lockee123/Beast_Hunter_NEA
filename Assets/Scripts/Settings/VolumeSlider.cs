using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    
    [SerializeField] private Slider MasterVolumeSlider;
    [SerializeField] private Slider SFXVolumeSlider;
    [SerializeField] private Slider MusicVolumeSlider;
    [SerializeField] private TextMeshProUGUI MasterVolumeText;
    [SerializeField] private TextMeshProUGUI SFXVolumeText;
    [SerializeField] private TextMeshProUGUI MusicVolumeText;

    void Start()
    {
        MasterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        SetMasterVolume(MasterVolumeSlider.value); // Set initial volume based on slider's starting value
        SFXVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        SetSFXVolume(SFXVolumeSlider.value); // Set initial SFX volume
        MusicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        SetMusicVolume(MusicVolumeSlider.value); // Set initial SFX volume
    }

    private void SetMasterVolume(float value)
    {
        if (value <= 0.001f) // slider at 0
        {
            audioMixer.SetFloat("MasterVolume", -80f); // full mute
            MasterVolumeText.text = "Muted"; // update text to show muted state
        }
        else
        {
            float normalized = value / 10f; // scale 0–10 → 0–1
            float volume = Mathf.Log10(normalized) * 20f;
            audioMixer.SetFloat("MasterVolume", volume);
            MasterVolumeText.text = value.ToString("0"); // update text to show volume level
        }
    }
    private void SetSFXVolume(float value)
    {
        if (value <= 0.001f) // slider at 0
        {
            audioMixer.SetFloat("SFXVolume", -80f); // full mute
            SFXVolumeText.text = "Muted"; // update text to show muted state
        }
        else
        {
            float normalized = value / 10f; // scale 0–10 → 0–1
            float volume = Mathf.Log10(normalized) * 20f;
            audioMixer.SetFloat("SFXVolume", volume);
            SFXVolumeText.text = value.ToString("0"); // update text to show volume level
        }
    }
    private void SetMusicVolume(float value)
    {
        if (value <= 0.001f) // slider at 0
        {
            audioMixer.SetFloat("MusicVolume", -80f); // full mute
            MusicVolumeText.text = "Muted"; // update text to show muted state
        }
        else
        {
            float normalized = value / 10f; // scale 0–10 → 0–1
            float volume = Mathf.Log10(normalized) * 20f;
            audioMixer.SetFloat("MusicVolume", volume);
            MusicVolumeText.text = value.ToString("0"); // update text to show volume level
        }
    }
}
