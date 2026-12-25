using System;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Google's consent form (UMP), shown only where the law asks for it, and the iOS
    /// tracking question when the AdMob console has that message set up. No ad may be
    /// requested until <see cref="CanRequestAds"/>.
    /// </summary>
    public sealed class AdConsent
    {
        public bool CanRequestAds => ConsentInformation.CanRequestAds();

        /// <summary>True where players must be able to change their answer later.</summary>
        public bool NeedsPrivacyOptions =>
            ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        /// <summary>Refreshes the consent state, asks if needed, then calls back on the main thread.</summary>
        public void Gather(Action onFinished)
        {
            ConsentInformation.Update(new ConsentRequestParameters(), updateError =>
            {
                if (updateError != null)
                {
                    // Offline, most likely; an answer from an earlier session still counts.
                    Finish("Ad consent could not be refreshed: " + updateError.Message, onFinished);
                    return;
                }

                MobileAdsEventExecutor.ExecuteInUpdate(() => ShowFormIfRequired(onFinished));
            });
        }

        public void ShowPrivacyOptions()
        {
            ConsentForm.ShowPrivacyOptionsForm(error => Finish(error?.Message, null));
        }

        private static void ShowFormIfRequired(Action onFinished)
        {
            ConsentForm.LoadAndShowConsentFormIfRequired(error => Finish(error?.Message, onFinished));
        }

        private static void Finish(string warning, Action onFinished)
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (!string.IsNullOrEmpty(warning))
                {
                    Debug.LogWarning("[Ads] " + warning);
                }

                onFinished?.Invoke();
            });
        }
    }
}
