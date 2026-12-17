using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundMixerManager : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider mainVolumeSlider;
    public Slider soundFXVolumeSlider;
    public Slider musicVolumeSlider;

    void Start()
    {
        LoadPlayerPrefs();
    }

    // Sliders should be set to Min = 0.0001, Max = 1 in the Inspector.
    // We convert the linear 0..1 value to decibels logarithmically,
    // so the slider feels natural and the bottom end is truly silent.
    private static float LinearToDecibel(float linear)
    {
        return Mathf.Log10(Mathf.Max(linear, 0.0001f)) * 20f;
    }

    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("masterVolume", LinearToDecibel(volume));
        SaveToPlayerPrefs();
    }

    public void SetSoundFXVolume(float volume)
    {
        audioMixer.SetFloat("soundFXVolume", LinearToDecibel(volume));
        SaveToPlayerPrefs();
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("musicVolume", LinearToDecibel(volume));
        SaveToPlayerPrefs();
    }

    #region Loading and saving sound settings into PlayerPrefs
    public void SaveToPlayerPrefs()
    {
        PlayerPrefs.SetFloat("masterVolume", mainVolumeSlider.value);
        PlayerPrefs.SetFloat("soundFXVolume", soundFXVolumeSlider.value);
        PlayerPrefs.SetFloat("musicVolume", musicVolumeSlider.value);
    }

    public void LoadPlayerPrefs()
    {
        // Default is now 1 (full volume), since 0 would mean "muted"
        float mainVolumeVal = PlayerPrefs.GetFloat("masterVolume", 1f);
        float soundFXVolumeVal = PlayerPrefs.GetFloat("soundFXVolume", 1f);
        float musicVolumeVal = PlayerPrefs.GetFloat("musicVolume", 1f);

        // SetValueWithoutNotify + manual Invoke guarantees the mixer updates
        // exactly once, even if the loaded value equals the slider's default.
        mainVolumeSlider.SetValueWithoutNotify(mainVolumeVal);
        soundFXVolumeSlider.SetValueWithoutNotify(soundFXVolumeVal);
        musicVolumeSlider.SetValueWithoutNotify(musicVolumeVal);

        mainVolumeSlider.onValueChanged.Invoke(mainVolumeVal);
        soundFXVolumeSlider.onValueChanged.Invoke(soundFXVolumeVal);
        musicVolumeSlider.onValueChanged.Invoke(musicVolumeVal);
    }
    #endregion
}