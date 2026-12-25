using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// The one place ads start from. Lives on the persistent app root. It waits for the
    /// game's own privacy popup, then for Google's consent form where one is required, and
    /// only then starts AdMob; until that is done nothing is ready and the game plays on.
    /// </summary>
    public sealed class AdsService : MonoBehaviour
    {
        [SerializeField] private AdsConfigSO config;

        private AdMobRewardedAds rewarded;
        private AdMobBanner banner;
        private AdConsent consent;
        private bool hasBegun;
        private bool isInitializing;

        public static AdsService Instance { get; private set; }

        public IRewardedAds Rewarded => rewarded;

        public IBannerAd Banner => banner;

        public int FirstBannerLevel => config.FirstBannerLevel;

        /// <summary>True where the player must be offered a way to change their ad privacy answer.</summary>
        public bool NeedsPrivacyOptions => hasBegun && consent.NeedsPrivacyOptions;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                enabled = false;
                return;
            }

            Instance = this;
            AdUnitIds units = config.ActiveUnits;
            rewarded = new AdMobRewardedAds(units.Rewarded, this);
            banner = new AdMobBanner(units.Banner);
            consent = new AdConsent();
        }

        private void Start()
        {
            // A first launch has not agreed to the privacy popup yet; the splash begins it then.
            if (FirstRunProfile.HasConsent())
            {
                Begin();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Begin()
        {
            if (hasBegun)
            {
                return;
            }

            hasBegun = true;
            MobileAds.SetiOSAppPauseOnBackground(true);

            // The store rating is for everyone, so the ads have to be as well.
            MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.G });

            // An answer from an earlier session is enough to start while this one refreshes.
            InitializeIfAllowed();
            consent.Gather(InitializeIfAllowed);
        }

        public void ShowPrivacyOptions()
        {
            consent.ShowPrivacyOptions();
        }

        private void InitializeIfAllowed()
        {
            if (isInitializing || !consent.CanRequestAds)
            {
                return;
            }

            isInitializing = true;
            MobileAds.Initialize(status => MobileAdsEventExecutor.ExecuteInUpdate(() => InitializedHandler(status)));
        }

        private void InitializedHandler(InitializationStatus status)
        {
            if (status == null)
            {
                Debug.LogWarning("[Ads] AdMob did not start.");
                isInitializing = false;
                return;
            }

            banner.Start();
            rewarded.Load();
        }

#if UNITY_EDITOR
        public void EditorLink(AdsConfigSO linkedConfig)
        {
            config = linkedConfig;
        }
#endif
    }
}
