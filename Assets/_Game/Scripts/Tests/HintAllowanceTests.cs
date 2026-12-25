using AirlinePop.SingleLine.Data;
using NUnit.Framework;

namespace AirlinePop.SingleLine.Tests
{
    public sealed class HintAllowanceTests
    {
        private sealed class MemoryStore : IHintUsageStore
        {
            public int Day { get; private set; }

            public int UsedCount { get; private set; }

            public void Save(int day, int usedCount)
            {
                Day = day;
                UsedCount = usedCount;
            }
        }

        [Test]
        public void TrySpend_StopsAtDailyLimit()
        {
            var allowance = new HintAllowance(new MemoryStore(), 3);

            Assert.That(allowance.TrySpend(100), Is.True);
            Assert.That(allowance.TrySpend(100), Is.True);
            Assert.That(allowance.TrySpend(100), Is.True);
            Assert.That(allowance.TrySpend(100), Is.False);
            Assert.That(allowance.Remaining(100), Is.EqualTo(0));
        }

        [Test]
        public void Remaining_IsFullAgainNextDay()
        {
            var allowance = new HintAllowance(new MemoryStore(), 3);
            allowance.TrySpend(100);

            Assert.That(allowance.Remaining(100), Is.EqualTo(2));
            Assert.That(allowance.Remaining(101), Is.EqualTo(3));
        }

        [Test]
        public void Refill_RestoresFullCountWithoutStacking()
        {
            var allowance = new HintAllowance(new MemoryStore(), 3);
            allowance.TrySpend(100);
            allowance.Refill(100);
            allowance.Refill(100);

            Assert.That(allowance.Remaining(100), Is.EqualTo(3));
        }

        [Test]
        public void Usage_SurvivesNewInstanceOverSameStore()
        {
            var store = new MemoryStore();
            new HintAllowance(store, 3).TrySpend(100);

            Assert.That(new HintAllowance(store, 3).Remaining(100), Is.EqualTo(2));
        }

        [Test]
        public void TrySpend_FailsWhenTurnedOff()
        {
            Assert.That(new HintAllowance(new MemoryStore(), 0).TrySpend(100), Is.False);
        }
    }
}
