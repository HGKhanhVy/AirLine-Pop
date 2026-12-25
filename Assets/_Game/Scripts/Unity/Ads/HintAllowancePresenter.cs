using AirlinePop.SingleLine.Core;
using AirlinePop.SingleLine.Data;
using TMPro;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Stands between the Hint button and the board: passes the request on while the day has
    /// hints left, and offers an ad for a fresh set once it has not. A hint is spent when it
    /// is actually shown, so one that finds nothing costs nothing.
    /// </summary>
    public sealed class HintAllowancePresenter : MonoBehaviour
    {
        [SerializeField] private GameplayHud hud;
        [SerializeField] private HintOfferView offer;
        [SerializeField] private PauseController pause;

        [Tooltip("The count on the Hint button.")]
        [SerializeField] private TMP_Text badgeLabel;

        private HintAllowance allowance;
        private IDayClock clock;
        private IRewardedAds ads;

        public void Initialize(HintAllowance hintAllowance, IDayClock dayClock, IRewardedAds rewardedAds)
        {
            allowance = hintAllowance;
            clock = dayClock;
            ads = rewardedAds;
            RefreshBadge();
        }

        private void OnEnable()
        {
            hud.OnHintPressed += HintPressedHandler;
            offer.OnWatch += WatchHandler;
            offer.OnLater += offer.Hide;
            GameplayEvents.OnHintResolved += HintResolvedHandler;
        }

        private void OnDisable()
        {
            hud.OnHintPressed -= HintPressedHandler;
            offer.OnWatch -= WatchHandler;
            offer.OnLater -= offer.Hide;
            GameplayEvents.OnHintResolved -= HintResolvedHandler;
        }

        private void HintPressedHandler()
        {
            if (allowance == null)
            {
                return;
            }

            if (allowance.Remaining(clock.Today) > 0)
            {
                GameplayEvents.RequestHint();
                return;
            }

            offer.Show(allowance.HintsPerDay, IsAdReady);
        }

        private void HintResolvedHandler(HintResult result)
        {
            if (allowance == null || result == null || result.NeedsRestart || result.Steps.Count == 0)
            {
                return;
            }

            allowance.TrySpend(clock.Today);
            RefreshBadge();
        }

        private void WatchHandler()
        {
            if (!IsAdReady)
            {
                offer.Refresh(allowance.HintsPerDay, false);
                return;
            }

            // The ad sends the app to the background, which would open the pause screen.
            pause.SetLocked(true);
            ads.Show(AdFinishedHandler);
        }

        private void AdFinishedHandler(bool isRewarded)
        {
            if (this == null)
            {
                return;
            }

            pause.SetLocked(false);

            if (!isRewarded)
            {
                offer.Refresh(allowance.HintsPerDay, IsAdReady);
                return;
            }

            allowance.Refill(clock.Today);
            RefreshBadge();
            offer.Hide();

            // The player asked for a hint to begin with, so the first of the new ones follows.
            GameplayEvents.RequestHint();
        }

        private bool IsAdReady => ads != null && ads.IsReady;

        private void RefreshBadge()
        {
            int remaining = allowance.Remaining(clock.Today);

            if (remaining > 0)
            {
                badgeLabel.SetText("{0}", remaining);
            }
            else
            {
                badgeLabel.text = Localization.Get("ads.badge");
            }
        }

#if UNITY_EDITOR
        public void EditorLink(GameplayHud linkedHud, HintOfferView linkedOffer, PauseController linkedPause, TMP_Text linkedBadge)
        {
            hud = linkedHud;
            offer = linkedOffer;
            pause = linkedPause;
            badgeLabel = linkedBadge;
        }
#endif
    }
}
