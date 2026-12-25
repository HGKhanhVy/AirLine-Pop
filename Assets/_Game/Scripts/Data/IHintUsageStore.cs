namespace AirlinePop.SingleLine.Data
{
    /// <summary>Remembers how many hints have been spent, and on which day.</summary>
    public interface IHintUsageStore
    {
        /// <summary>The day the count belongs to, as <see cref="HintAllowance"/> was given it.</summary>
        int Day { get; }

        int UsedCount { get; }

        void Save(int day, int usedCount);
    }
}
