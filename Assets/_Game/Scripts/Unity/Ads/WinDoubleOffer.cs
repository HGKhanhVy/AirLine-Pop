using UnityEngine;
using UnityEngine.UI;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// The win card's offer to double the flight's coins for watching an ad. The coins of
    /// the flight itself are already saved by then; this pays the same again on top.
    /// </summary>
    public sealed class WinDoubleOffer : MonoBehaviour
    {
        [SerializeField] private Button button;

        private IRewardedAds ads;
        private PlayerProfile profile;
        private int coins;
        private bool isPaid;

        /// <summary>True while the ad is up, when the win card has to wait.</summary>
        public bool IsWatching { get; private set; }

        public void Initialize(IRewardedAds rewardedAds, PlayerProfile playerProfile)
        {
            ads = rewardedAds;
            profile = playerProfile;
        }

        private void OnEnable()
        {
            button.onClick.AddListener(WatchHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(WatchHandler);
        }

        /// <summary>Puts the offer on the card, if there are coins to double and an ad to show.</summary>
        public bool TryOffer(int flightCoins)
        {
            coins = flightCoins;
            isPaid = false;
            bool isOffered = coins > 0 && ads != null && ads.IsReady;
            button.gameObject.SetActive(isOffered);
            return isOffered;
        }

        public void Withdraw()
        {
            button.gameObject.SetActive(false);
        }

        /// <summary>True once, after the ad has paid out; hands back the flight's new total.</summary>
        public bool TryTakeTotal(out int total)
        {
            total = coins * 2;
            bool wasPaid = isPaid;
            isPaid = false;
            return wasPaid;
        }

        /// <summary>Whether a tap lands on the offer rather than on the card, which it would dismiss.</summary>
        public bool Covers(Vector2 screenPoint)
        {
            // Overlay canvas: no camera.
            return button.gameObject.activeInHierarchy &&
                RectTransformUtility.RectangleContainsScreenPoint((RectTransform)button.transform, screenPoint, null);
        }

        private void WatchHandler()
        {
            if (IsWatching || ads == null || !ads.IsReady)
            {
                return;
            }

            IsWatching = true;
            Withdraw();
            ads.Show(AdFinishedHandler);
        }

        private void AdFinishedHandler(bool isRewarded)
        {
            IsWatching = false;

            if (!isRewarded)
            {
                return;
            }

            isPaid = true;
            profile.AddCoins(coins);
            GameplayEvents.RaiseCoinBalanceChanged(profile.Coins);
        }

#if UNITY_EDITOR
        public void EditorLink(Button linkedButton)
        {
            button = linkedButton;
        }
#endif
    }
}
