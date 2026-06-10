using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TargetPointToWin : MonoBehaviour
{
    public TextMeshProUGUI TargetPointText;

    void Start()
    {
        this.GetComponent<Slider>().onValueChanged.AddListener(delegate { ValueChangeCheck(); });
    }
    public static class GameSettings
    {
        public static float TargetRounds = 1;
    }

    private void ValueChangeCheck()
    {
        GameSettings.TargetRounds = this.GetComponent<Slider>().value;
        TargetPointText.text = GameSettings.TargetRounds.ToString();
    }
}
