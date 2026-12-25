using UnityEngine;
using UnityEngine.UI;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// The way back to Google's consent form, in Home's settings. Shown only to players in
    /// regions where they must be able to change their answer.
    /// </summary>
    public sealed class AdPrivacyButton : MonoBehaviour
    {
        [SerializeField] private Button button;

        // The settings popup is switched off while closed, so this runs each time it opens.
        private void OnEnable()
        {
            button.onClick.AddListener(OpenHandler);
            AdsService ads = AdsService.Instance;
            button.gameObject.SetActive(ads != null && ads.NeedsPrivacyOptions);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(OpenHandler);
        }

        private void OpenHandler()
        {
            AdsService.Instance.ShowPrivacyOptions();
        }

#if UNITY_EDITOR
        public void EditorLink(Button linkedButton)
        {
            button = linkedButton;
        }
#endif
    }
}
