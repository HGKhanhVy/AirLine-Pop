using System;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>An ad the player chooses to watch in return for something.</summary>
    public interface IRewardedAds
    {
        /// <summary>True when an ad is loaded and can open at once.</summary>
        bool IsReady { get; }

        /// <summary>
        /// Shows the ad and calls back once, on the main thread, after it closes: true only
        /// when the player watched enough to earn the reward.
        /// </summary>
        void Show(Action<bool> onFinished);
    }
}
