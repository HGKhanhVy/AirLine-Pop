using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// The game's AdMob ad units and where ads may appear. The AdMob app IDs are not here:
    /// the plugin reads them from Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.
    /// </summary>
    [CreateAssetMenu(menuName = "AirLine Pop/Ads Config", fileName = "AdsConfig")]
    public sealed class AdsConfigSO : ScriptableObject
    {
        [Tooltip("Used by release builds only. The editor and development builds always show Google's test ads.")]
        [SerializeField] private AdUnitIds android = new AdUnitIds();

        [SerializeField] private AdUnitIds ios = new AdUnitIds();

        [Tooltip("The first flight with a banner, so new players meet the game before its ads.")]
        [SerializeField, Min(1)] private int firstBannerLevel = 6;

        public AdUnitIds Android => android;

        public AdUnitIds Ios => ios;

        public int FirstBannerLevel => firstBannerLevel;

        /// <summary>
        /// The units this build asks for. Test units outside release builds are what keeps
        /// the team's own taps from counting as invalid traffic on the real account.
        /// </summary>
        public AdUnitIds ActiveUnits
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return AdMobTestIds.Units;
#elif UNITY_IOS
                return ios;
#else
                return android;
#endif
            }
        }
    }
}
