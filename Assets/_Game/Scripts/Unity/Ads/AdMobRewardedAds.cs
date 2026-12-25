using System;
using System.Collections;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Keeps one AdMob rewarded ad loaded ahead of time. The plugin calls back off the main
    /// thread, so everything it reports is handed over before it touches the game.
    /// </summary>
    public sealed class AdMobRewardedAds : IRewardedAds
    {
        private const float FirstRetrySeconds = 10f;
        private const float LongestRetrySeconds = 300f;

        // AdMob drops a loaded ad after an hour; it is replaced a little before that.
        private const float FreshSeconds = 55f * 60f;

        // The reward can arrive just after the close does.
        private const float RewardGraceSeconds = 0.5f;

        private readonly string unitId;
        private readonly MonoBehaviour host;

        private RewardedAd ad;
        private Coroutine scheduledLoad;
        private Action<bool> finished;
        private float retrySeconds = FirstRetrySeconds;
        private bool isShowing;
        private bool isEarned;

        public AdMobRewardedAds(string unitId, MonoBehaviour host)
        {
            this.unitId = unitId;
            this.host = host;
        }

        public bool IsReady => !isShowing && ad != null && ad.CanShowAd();

        public void Load()
        {
            scheduledLoad = null;

            if (string.IsNullOrEmpty(unitId) || isShowing)
            {
                return;
            }

            DestroyAd();
            RewardedAd.Load(unitId, new AdRequest(), (loaded, error) =>
            {
                string problem = error?.GetMessage();
                MobileAdsEventExecutor.ExecuteInUpdate(() => LoadedHandler(loaded, problem));
            });
        }

        public void Show(Action<bool> onFinished)
        {
            if (!IsReady)
            {
                onFinished?.Invoke(false);
                return;
            }

            CancelScheduledLoad();
            isShowing = true;
            isEarned = false;
            finished = onFinished;
            ad.Show(reward => MobileAdsEventExecutor.ExecuteInUpdate(() => isEarned = true));
        }

        private void LoadedHandler(RewardedAd loaded, string problem)
        {
            if (loaded == null)
            {
                Debug.LogWarning("[Ads] No rewarded ad: " + problem);
                ScheduleLoad(retrySeconds);
                retrySeconds = Mathf.Min(retrySeconds * 2f, LongestRetrySeconds);
                return;
            }

            retrySeconds = FirstRetrySeconds;
            ad = loaded;
            ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(ClosedHandler);
            ad.OnAdFullScreenContentFailed += error => MobileAdsEventExecutor.ExecuteInUpdate(Finish);
            ScheduleLoad(FreshSeconds);
        }

        private void ClosedHandler()
        {
            host.StartCoroutine(FinishAfterReward());
        }

        private IEnumerator FinishAfterReward()
        {
            float deadline = Time.realtimeSinceStartup + RewardGraceSeconds;

            while (!isEarned && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Finish();
        }

        private void Finish()
        {
            if (!isShowing)
            {
                return;
            }

            isShowing = false;
            Action<bool> callback = finished;
            finished = null;
            Load();
            callback?.Invoke(isEarned);
        }

        private void ScheduleLoad(float seconds)
        {
            CancelScheduledLoad();
            scheduledLoad = host.StartCoroutine(LoadAfter(seconds));
        }

        private IEnumerator LoadAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Load();
        }

        private void CancelScheduledLoad()
        {
            if (scheduledLoad != null)
            {
                host.StopCoroutine(scheduledLoad);
                scheduledLoad = null;
            }
        }

        private void DestroyAd()
        {
            ad?.Destroy();
            ad = null;
        }
    }
}
