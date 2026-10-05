using UnityEngine;
using UnityEngine.UI;

namespace Tanks.Complete
{
    public class AudioSettingUI : MonoBehaviour
    {
        public Slider masterSlider;
        public Slider musicSlider;
        public Slider sfxSlider;

        private void Start()
        {
            masterSlider.value =
                AudioManager.Instance.GetMasterVolume();

            musicSlider.value =
                AudioManager.Instance.GetMusicVolume();

            sfxSlider.value =
                AudioManager.Instance.GetSFXVolume();
        }

        public void SetMaster(float value)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }

        public void SetMusic(float value)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }

        public void SetSFX(float value)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }
    }
}