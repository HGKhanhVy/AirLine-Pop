namespace AirlinePop.SingleLine.Unity
{
    /// <summary>The strip along the bottom of the screen.</summary>
    public interface IBannerAd
    {
        /// <summary>True once ads are allowed and running, so a banner may take up space.</summary>
        bool IsAvailable { get; }

        /// <summary>Screen pixels the strip covers above the safe area's bottom edge.</summary>
        float HeightInPixels { get; }

        void Show();

        void Hide();
    }
}
