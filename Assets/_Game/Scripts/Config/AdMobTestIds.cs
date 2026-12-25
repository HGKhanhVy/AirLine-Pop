namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Google's public test IDs (developers.google.com/admob/unity/test-ads). They always
    /// fill, earn nothing, and must never reach the stores.
    /// </summary>
    public static class AdMobTestIds
    {
        /// <summary>The account every test ID belongs to; an ID holding this is not the game's own.</summary>
        public const string Publisher = "ca-app-pub-3940256099942544";

        public const string AndroidAppId = Publisher + "~3347511713";
        public const string IosAppId = Publisher + "~1458002511";

#if UNITY_IOS
        public static readonly AdUnitIds Units = new AdUnitIds(Publisher + "/2435281174", Publisher + "/1712485313");
#else
        public static readonly AdUnitIds Units = new AdUnitIds(Publisher + "/9214589741", Publisher + "/5224354917");
#endif
    }
}
