using System;
using AirlinePop.SingleLine.Data;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>Keeps the day's spent hints in the saved profile, so closing the game does not bring them back.</summary>
    public sealed class ProfileHintUsageStore : IHintUsageStore
    {
        private const string DayKey = "hint_day";
        private const string UsedKey = "hint_used";

        private readonly PlayerProfile profile;

        public ProfileHintUsageStore(PlayerProfile profile)
        {
            this.profile = profile ?? throw new ArgumentNullException(nameof(profile));
        }

        public int Day => profile.Get<int>(DayKey);

        public int UsedCount => profile.Get<int>(UsedKey);

        public void Save(int day, int usedCount)
        {
            profile.Set(DayKey, day);
            profile.Set(UsedKey, usedCount);
        }
    }
}
