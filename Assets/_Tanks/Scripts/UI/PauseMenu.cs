using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Tanks.Complete
{
    // Handle a simple pause menu displaying the control and allowing to restart the game or quit it.
    public class PauseMenu : MonoBehaviour
    {
        public RectTransform m_PauseMenuRoot;           // Reference to the root Transform of the Pause Menu
        public RectTransform m_PauseMenuButtonsRoot;    // Reference to the root containing the button of the menu
        public Button m_ControlScreenButton;            // Reference to the button opening the control screen
        public Button m_VolumesMenuButton;


        public RectTransform m_VolumesMenuRoot;        // Reference to the root of the Volume Screen
        public Button m_VolumesMenuBackButton;         // Reference to the button that allow to go back to the Pause Menu from Volume screen


        public RectTransform m_ControlMenuRoot;         // Reference to the root of the Control Screen
        public Button m_ControlMenuBackButton;          // Reference to the button that allow to go back to the Pause Menu from Control screen

        public Button m_SelectTankButton;               // Reference to the button that go back to tank selection
        public Button m_BackToMenuButton;
        public Button m_ResumeButton;                     // Reference to the button that quit the Game

        public void Init()
        {
            // Setup clicking on the back button on the Control Screen disabling the Control Screen and re-enabling the pause menu buttons
            m_ControlMenuBackButton.onClick.AddListener(() =>
            {
                m_ControlMenuRoot.gameObject.SetActive(false);
                m_PauseMenuButtonsRoot.gameObject.SetActive(true);
                m_VolumesMenuRoot.gameObject.SetActive(false);
            });

            //m_PauseMenuButtonsRoot.gameObject.SetActive(false);
            
            // Setup clicking on the Control button enabling the Control Screen and disabling the pause menu buttons
            m_ControlScreenButton.onClick.AddListener(() =>
            {
                m_ControlMenuRoot.gameObject.SetActive(true);
                m_PauseMenuButtonsRoot.gameObject.SetActive(false);
                m_VolumesMenuRoot.gameObject.SetActive(false);
            });

            m_VolumesMenuBackButton.onClick.AddListener(() =>
            {
                m_ControlMenuRoot.gameObject.SetActive(false);
                m_PauseMenuButtonsRoot.gameObject.SetActive(true);
                m_VolumesMenuRoot.gameObject.SetActive(false);
            });

            m_VolumesMenuButton.onClick.AddListener(() =>
            {
                m_ControlMenuRoot.gameObject.SetActive(false);
                m_PauseMenuButtonsRoot.gameObject.SetActive(false);
                m_VolumesMenuRoot.gameObject.SetActive(true);
            });

            // Setup clicking on the Tank Selection button reloading the scene (effectively sending back to the main menu)
            m_SelectTankButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1.0f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            });

            m_BackToMenuButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            });

            m_ResumeButton.onClick.AddListener(() =>
            {
                TogglePause();
            });
        }
    
        public void TogglePause()
        {
            if (m_PauseMenuRoot != null)
            {
                // When toggling, swap the value of active for the pause menu root.
                bool state = !m_PauseMenuRoot.gameObject.activeSelf;
                m_PauseMenuRoot.gameObject.SetActive(state);

                // set the time scale to 0.0f, which is a simple way of "pausing" the game as everything will return 0 as 
                // delta time and nothing will move anymore.
                Time.timeScale = state ? 0.0f : 1.0f;

                m_ControlMenuRoot.gameObject.SetActive(false);
                m_PauseMenuButtonsRoot.gameObject.SetActive(true);
            }
        }
    }
}