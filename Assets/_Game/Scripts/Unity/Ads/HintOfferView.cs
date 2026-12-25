using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>The popup that offers more hints for watching an ad. Display only.</summary>
    public sealed class HintOfferView : MonoBehaviour
    {
        [SerializeField] private ModalPanel modal;
        [SerializeField] private TMP_Text bodyLabel;
        [SerializeField] private Button watchButton;
        [SerializeField] private Button laterButton;

        public event Action OnWatch;

        public event Action OnLater;

        public bool IsShown => modal.IsShown;

        private void OnEnable()
        {
            watchButton.onClick.AddListener(WatchHandler);
            laterButton.onClick.AddListener(LaterHandler);
        }

        private void OnDisable()
        {
            watchButton.onClick.RemoveListener(WatchHandler);
            laterButton.onClick.RemoveListener(LaterHandler);
        }

        public void Show(int hints, bool isAdReady)
        {
            modal.Show();
            Refresh(hints, isAdReady);
        }

        public void Refresh(int hints, bool isAdReady)
        {
            bodyLabel.text = isAdReady ? Localization.Format("hintOffer.body", hints) : Localization.Get("hintOffer.noAd");
            watchButton.interactable = isAdReady;
        }

        public void Hide()
        {
            modal.Hide();
        }

        private void WatchHandler()
        {
            OnWatch?.Invoke();
        }

        private void LaterHandler()
        {
            OnLater?.Invoke();
        }

#if UNITY_EDITOR
        public void EditorLink(ModalPanel linkedModal, TMP_Text linkedBody, Button linkedWatch, Button linkedLater)
        {
            modal = linkedModal;
            bodyLabel = linkedBody;
            watchButton = linkedWatch;
            laterButton = linkedLater;
        }
#endif
    }
}
