using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

namespace Tanks.Complete
{
    public class MainMenu : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject MainPanel;
        public GameObject MapSelectionPanel;
        public GameObject SettingPanel;
        public GameObject VolumePanel;
        public GameObject ControlPanel;

        private void Start()
        {
            OpenMainMenu();

        }

        // MAIN MENU
        public void OpenMainMenu()
        {
            MainPanel.SetActive(true);
            MapSelectionPanel.SetActive(false);
            SettingPanel.SetActive(false);
            VolumePanel.SetActive(false);
            ControlPanel.SetActive(false);
        }

        // START BUTTON
        public void OpenMapSelection()
        {
            MainPanel.SetActive(false);
            MapSelectionPanel.SetActive(true);
            SettingPanel.SetActive(false);
            VolumePanel.SetActive(false);
            ControlPanel.SetActive(false);
        }

        // SETTINGS BUTTON
        public void OpenSettings()
        {
            MainPanel.SetActive(false);
            MapSelectionPanel.SetActive(false);
            SettingPanel.SetActive(true);
            VolumePanel.SetActive(false);
            ControlPanel.SetActive(false);
        }

        public void OpenVolumeSettings()
        {
            MainPanel.SetActive(false);
            MapSelectionPanel.SetActive(false);
            SettingPanel.SetActive(false);
            VolumePanel.SetActive(true);
            ControlPanel.SetActive(false);
        }

        public void OpenControlSettings()
        {
            MainPanel.SetActive(false);
            MapSelectionPanel.SetActive(false);
            SettingPanel.SetActive(false);
            VolumePanel.SetActive(false);
            ControlPanel.SetActive(true);
        }

        // BACK BUTTON
        public void BackToMainMenu()
        {
            OpenMainMenu();
        }

        // MAP LOADING
        public void LoadMap(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        // QUIT BUTTON
        public void QuitGame()
        {
            Debug.Log("Quit Game");

            Application.Quit();
        }
    }
}