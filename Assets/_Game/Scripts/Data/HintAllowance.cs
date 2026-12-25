using System;

namespace AirlinePop.SingleLine.Data
{
    /// <summary>
    /// The day's free hints, shared by every level. They come back in full each new day, or
    /// sooner through <see cref="Refill"/>, which a watched ad earns.
    /// </summary>
    public sealed class HintAllowance
    {
        private readonly IHintUsageStore store;

        public HintAllowance(IHintUsageStore store, int hintsPerDay)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            HintsPerDay = Math.Max(0, hintsPerDay);
        }

        /// <summary>How many hints a new day, or a refill, brings.</summary>
        public int HintsPerDay { get; }

        public int Remaining(int today)
        {
            return Math.Max(0, HintsPerDay - UsedOn(today));
        }

        /// <summary>Spends one hint; false when none are left.</summary>
        public bool TrySpend(int today)
        {
            if (Remaining(today) == 0)
            {
                return false;
            }

            store.Save(today, UsedOn(today) + 1);
            return true;
        }

        /// <summary>Brings the hints back to a full day's worth; it never stacks above that.</summary>
        public void Refill(int today)
        {
            store.Save(today, 0);
        }

        private int UsedOn(int today)
        {
            return store.Day == today ? store.UsedCount : 0;
        }
    }
}
