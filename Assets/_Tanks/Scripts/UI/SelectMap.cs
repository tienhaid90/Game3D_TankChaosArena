using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static TargetPointToWin;

namespace Tanks.Complete
{
    public class MapSelectionMenu : MonoBehaviour
    {
        [Header("Preview Panels")]
        public GameObject desrtPreview;
        public GameObject forestPreview;
        public GameObject lunarPreview;

        [Header("Map Buttons")]
        public Button desertButton;
        public Button forestButton;
        public Button lunarButton;

        [Header("Target Point To Win")]
        public Slider targetPointSlider;


        [Header("Confirm Button")]
        public Button confirmButton;

        [Header("Button Colors")]
        public Color selectedColor = Color.green;
        public Color normalColor = Color.white;

        private string selectedScene;

        private void Start()
        {
            SelectDesertMap();
        }

        // SELECT MAP
        public void SelectDesertMap()
        {
            selectedScene = "DesertMap";

            desrtPreview.gameObject.SetActive(true);
            forestPreview.gameObject.SetActive(false);
            lunarPreview.gameObject.SetActive(false);

            confirmButton.interactable = true;
            UpdateButtonVisual(desertButton);
        }

        public void SelectForestMap()
        {
            selectedScene = "ForestMap";

            desrtPreview.gameObject.SetActive(false);
            forestPreview.gameObject.SetActive(true);
            lunarPreview.gameObject.SetActive(false);

            confirmButton.interactable = true;
            UpdateButtonVisual(forestButton);
        }

        public void SelectLunarMap()
        {
            selectedScene = "LunarMap";

            desrtPreview.gameObject.SetActive(false);
            forestPreview.gameObject.SetActive(false);
            lunarPreview.gameObject.SetActive(true);

            confirmButton.interactable = true;
            UpdateButtonVisual(lunarButton);
        }

        // CONFIRM
        public void ConfirmSelection()
        {
            if (string.IsNullOrEmpty(selectedScene))
            {
                Debug.LogWarning("No Map Selected");
                return;
            }

            GameSettings.TargetRounds = Mathf.RoundToInt(targetPointSlider.value);

            SceneManager.LoadScene(selectedScene);
        }

        // BUTTON VISUAL
        private void UpdateButtonVisual(Button selectedButton)
        {
            desertButton.image.color = normalColor;
            forestButton.image.color = normalColor;
            lunarButton.image.color = normalColor;

            selectedButton.image.color = selectedColor;
        }

        //Reset

        public void ResetSeletion()
        {
            confirmButton.interactable = false;

            desrtPreview.gameObject.SetActive(false);
            forestPreview.gameObject.SetActive(false);
            lunarPreview.gameObject.SetActive(false);

            selectedScene = string.Empty;

            desertButton.image.color = normalColor;
            forestButton.image.color = normalColor;
            lunarButton.image.color = normalColor;
        }
    }
}