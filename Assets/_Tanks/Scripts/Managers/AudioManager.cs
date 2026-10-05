using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace Tanks.Complete
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [SerializeField]
        private AudioMixer mixer;

        [Header("Audio Button")]
        public AudioSource audioSource;

        public AudioClip hoverClip;
        public AudioClip clickClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            DontDestroyOnLoad(gameObject);

            LoadVolumes();

            SetMasterVolume(1f);
            SetMusicVolume(1f);
            SetSFXVolume(1f);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            LoadVolumes();
        }

        public void SetMasterVolume(float volume)
        {
            mixer.SetFloat(
                "MasterVolume",
                Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);

            PlayerPrefs.SetFloat(
                "MasterVolume",
                volume);
        }

        public void SetMusicVolume(float volume)
        {
            mixer.SetFloat(
                "MusicVolume",
                Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);

            PlayerPrefs.SetFloat(
                "MusicVolume",
                volume);
        }

        public void SetSFXVolume(float volume)
        {
            mixer.SetFloat(
                "SFXVolume",
                Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);

            PlayerPrefs.SetFloat(
                "SFXVolume",
                volume);
        }

        public float GetMasterVolume()
        {
            return PlayerPrefs.GetFloat(
                "MasterVolume",
                1f);
        }

        public float GetMusicVolume()
        {
            return PlayerPrefs.GetFloat(
                "MusicVolume",
                1f);
        }

        public float GetSFXVolume()
        {
            return PlayerPrefs.GetFloat(
                "SFXVolume",
                1f);
        }

        private void LoadVolumes()
        {
            SetMasterVolume(GetMasterVolume());
            SetMusicVolume(GetMusicVolume());
            SetSFXVolume(GetSFXVolume());
        }

        private float lastHoverTime;

        public void PlayHover()
        {
            if (Time.unscaledTime - lastHoverTime < 0.05f)
                return;

            lastHoverTime = Time.unscaledTime;

            audioSource.PlayOneShot(hoverClip);
        }

        public void PlayClick()
        {
            audioSource.PlayOneShot(clickClip);
        }
    }
}