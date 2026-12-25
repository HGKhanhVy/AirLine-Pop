using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// One AdMob banner across the bottom, made once and then only shown or hidden.
    /// AdMob refreshes it by itself; a load that failed is tried again on the next show.
    /// </summary>
    public sealed class AdMobBanner : IBannerAd
    {
        // A phone's adaptive banner is about this tall; used only if the view cannot be measured.
        private const float FallbackHeight = 60f;

        private readonly string unitId;

        private BannerView view;
        private bool needsLoad = true;

        public AdMobBanner(string unitId)
        {
            this.unitId = unitId;
        }

        public bool IsAvailable => view != null;

        public float HeightInPixels { get; private set; }

        /// <summary>
        /// Called once the ads SDK is running. The view is made at once, empty and so unseen,
        /// because an adaptive size has no height until a view has worked it out.
        /// </summary>
        public void Start()
        {
            if (string.IsNullOrEmpty(unitId) || view != null)
            {
                return;
            }

            AdSize size = AdSize.GetPortraitAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
            view = new BannerView(unitId, size, AdPosition.Bottom);
            view.OnBannerAdLoadFailed += error =>
            {
                string problem = error?.GetMessage();
                MobileAdsEventExecutor.ExecuteInUpdate(() => LoadFailedHandler(problem));
            };

            float measured = view.GetHeightInPixels();
            HeightInPixels = measured > 0f ? measured : FallbackHeight * MobileAds.Utils.GetDeviceScale();
        }

        public void Show()
        {
            if (view == null)
            {
                return;
            }

            if (needsLoad)
            {
                needsLoad = false;
                view.LoadAd(new AdRequest());
            }

            view.Show();
        }

        public void Hide()
        {
            view?.Hide();
        }

        private void LoadFailedHandler(string problem)
        {
            needsLoad = true;
            Debug.LogWarning("[Ads] No banner: " + problem);
        }
    }
}
