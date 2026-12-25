using System;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>One platform's AdMob ad units.</summary>
    [Serializable]
    public sealed class AdUnitIds
    {
        [SerializeField] private string banner = string.Empty;
        [SerializeField] private string rewarded = string.Empty;

        public AdUnitIds()
        {
        }

        public AdUnitIds(string banner, string rewarded)
        {
            this.banner = banner;
            this.rewarded = rewarded;
        }

        public string Banner => banner.Trim();

        public string Rewarded => rewarded.Trim();
    }
}
