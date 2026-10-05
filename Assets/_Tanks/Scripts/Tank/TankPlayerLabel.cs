using TMPro;
using UnityEngine;

namespace Tanks.Complete
{
    public class TankPlayerLabel : MonoBehaviour
    {
        private Camera mainCamera;

        public TextMeshProUGUI playerText;
        public Color playerColor;

        private void Start()
        {
            mainCamera = Camera.main;
            playerText.color = playerColor;
        }

        private void LateUpdate()
        {
            if (mainCamera == null)
                return;

            transform.LookAt(
                transform.position +
                mainCamera.transform.rotation * Vector3.forward,
                mainCamera.transform.rotation * Vector3.up
            );
        }
    }
}