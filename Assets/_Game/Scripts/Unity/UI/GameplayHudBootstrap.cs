using AirlinePop.SingleLine.Data;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Composition root of the gameplay HUD: builds the settings and navigation services
    /// over the app's audio, haptics and scene cover, finds the player's companion cat in the save, and hands
    /// them to the pause and win controllers. The views below never look anything up.
    /// </summary>
    public sealed class GameplayHudBootstrap : MonoBehaviour
    {
        [SerializeField] private CatCatalogSO catalog;
        [SerializeField] private PauseController pause;
        [SerializeField] private WinSequenceController win;
        [SerializeField] private CatPortraitStage portraitStage;

        [Tooltip("His Majesty the VIP guest, shown on the win card after a VIP flight.")]
        [SerializeField] private CatView vipGuest;

        [Header("Hints and ads")]
        [SerializeField] private EconomyConfigSO economy;
        [SerializeField] private HintAllowancePresenter hints;
        [SerializeField] private WinDoubleOffer doubleOffer;
        [SerializeField] private BannerAdPresenter banner;

        // Start rather than Awake: the app root's services register in their own Awake.
        private void Start()
        {
            PlayerProfile profile = PlayerProfile.Instance;
            var settings = new SettingsService(GameAudio.Instance, DeviceHaptics.Instance);
            var navigator = new SceneNavigator(SceneTransition.Instance);

            portraitStage.Initialize(FindCompanion(profile));
            portraitStage.InitializeGuest(vipGuest);
            pause.Initialize(settings, navigator);
            win.Initialize(portraitStage, catalog);
            InitializeAds(profile);
        }

        /// <summary>Hints are counted with or without ads; the rest needs the ads service running.</summary>
        private void InitializeAds(PlayerProfile profile)
        {
            AdsService ads = AdsService.Instance;
            IRewardedAds rewarded = ads == null ? null : ads.Rewarded;
            hints.Initialize(new HintAllowance(new ProfileHintUsageStore(profile), economy.FreeHintsPerDay), new LocalDayClock(), rewarded);
            doubleOffer.Initialize(rewarded, profile);

            if (ads != null)
            {
                banner.Initialize(ads.Banner, ads.FirstBannerLevel);
            }
        }

        private CatView FindCompanion(PlayerProfile profile)
        {
            if (profile == null || catalog == null)
            {
                return null;
            }

            CatBreedSO breed = catalog.Find(new ProfileCollectionStore(profile).State.companionCatId);

            // A save from before the cat room has no companion yet; show the starter.
            if (breed == null && catalog.Breeds.Count > 0)
            {
                breed = catalog.Breeds[0];
            }

            return breed == null ? null : breed.Prefab;
        }

#if UNITY_EDITOR
        public void EditorLink(CatCatalogSO linkedCatalog, PauseController linkedPause, WinSequenceController linkedWin, CatPortraitStage linkedStage,
            CatView linkedVipGuest)
        {
            vipGuest = linkedVipGuest;
            catalog = linkedCatalog;
            pause = linkedPause;
            win = linkedWin;
            portraitStage = linkedStage;
        }

        public void EditorLinkAds(EconomyConfigSO linkedEconomy, HintAllowancePresenter linkedHints, WinDoubleOffer linkedOffer,
            BannerAdPresenter linkedBanner)
        {
            economy = linkedEconomy;
            hints = linkedHints;
            doubleOffer = linkedOffer;
            banner = linkedBanner;
        }
#endif
    }
}
