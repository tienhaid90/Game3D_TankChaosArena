using UnityEngine;
using UnityEngine.EventSystems;

namespace Tanks.Complete
{
    public class AudioSettingButton : MonoBehaviour,
        IPointerEnterHandler,
        IPointerClickHandler,
        IPointerExitHandler
    {
        private Vector3 originalScale;
        private Vector3 targetScale;

        private void Awake()
        {
            originalScale = transform.localScale;
            targetScale = originalScale;
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                targetScale,
                10f * Time.unscaledDeltaTime);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            AudioManager.Instance.PlayHover();

            targetScale = originalScale * 1.1f;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            AudioManager.Instance.PlayClick();
            targetScale = originalScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = originalScale;
        }
    }
}