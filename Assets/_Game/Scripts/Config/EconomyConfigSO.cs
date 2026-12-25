using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Economy and care numbers from GDD 5 and 6. All are playtest starting points, so
    /// they live here rather than in code.
    /// </summary>
    [CreateAssetMenu(menuName = "AirLine Pop/Economy Config", fileName = "EconomyConfig")]
    public sealed class EconomyConfigSO : ScriptableObject
    {
        [Header("Coins")]
        [Tooltip("Coins a brand new save starts with.")]
        [SerializeField, Min(0)] private int startingCoins = 160;

        [SerializeField, Min(0)] private int firstClearCoins = 80;

        [Tooltip("Coins for replaying a level already beaten.")]
        [SerializeField, Min(0)] private int replayCoins = 10;

        [Tooltip("How many replays pay each day. With the replay coins this caps a day of replaying at about one new level's worth.")]
        [SerializeField, Min(0)] private int paidReplaysPerDay = 8;

        [Header("Hints")]
        [Tooltip("Free hints each day, shared by every level. A watched ad brings the same number back.")]
        [SerializeField, Min(0)] private int freeHintsPerDay = 3;

        [Header("Storm flights")]
        [Tooltip("Paid on top of the first-clear coins for landing a city's storm flight. Equal to the first-clear coins doubles them.")]
        [SerializeField, Min(0)] private int stormBonusCoins = 80;

        [Header("Daily flight")]
        [Tooltip("The first flight the daily flight opens after, so new players meet the basics first.")]
        [SerializeField, Min(1)] private int dailyFlightUnlockLevel = 15;

        [SerializeField, Min(0)] private int dailyFlightCoins = 100;

        [Tooltip("Extra coins for each day in a row the daily flight has been flown.")]
        [SerializeField, Min(0)] private int dailyCoinsPerDayInRow = 20;

        [Tooltip("Days in a row beyond this pay no more.")]
        [SerializeField, Min(1)] private int dailyMaxDaysCounted = 7;

        [Header("Food")]
        [SerializeField, Min(0)] private int foodPrice = 40;

        [Tooltip("Snack bundles sold in the shop; bigger ones cost less per snack.")]
        [SerializeField] private SnackPack[] snackPacks = { new SnackPack(1, 40), new SnackPack(5, 180), new SnackPack(10, 320) };
        [SerializeField, Min(0)] private int starterFood = 3;
        [SerializeField, Min(1)] private int maxFoodPerPurchase = 10;

        [Header("Care")]
        [SerializeField, Min(0)] private int petBond = 2;
        [SerializeField, Min(0)] private int playBond = 3;
        [SerializeField, Min(0)] private int mealBond = 10;
        [SerializeField, Min(0)] private int rewardedMealsPerDay = 3;

        [Tooltip("Cumulative bond needed for each level; the first entry is level 1.")]
        [SerializeField] private int[] bondLevelThresholds = { 0, 20, 60, 120, 200 };

        [Tooltip("How many loyalty cards there are, one per bond level; their names are tier.0, tier.1... in the localization table.")]
        [SerializeField, Min(1)] private int loyaltyTierCount = 5;

        [Header("Daily gift")]
        [Tooltip("Coins a regular brings once a day, by loyalty card: New guest, Bronze, Silver, Gold, Diamond. " +
                 "Zero means no gift at that card.")]
        [SerializeField] private int[] dailyGiftCoins = { 0, 10, 20, 35, 50 };

        [Header("Room")]
        [SerializeField, Range(1, 8)] private int maxVisibleCats = 4;

        public int StartingCoins => startingCoins;

        public int FirstClearCoins => firstClearCoins;

        public int FreeHintsPerDay => freeHintsPerDay;

        public int StormBonusCoins => stormBonusCoins;

        public int DailyFlightUnlockLevel => dailyFlightUnlockLevel;

        public int DailyFlightCoins => dailyFlightCoins;

        public int DailyCoinsPerDayInRow => dailyCoinsPerDayInRow;

        public int DailyMaxDaysCounted => dailyMaxDaysCounted;

        public int ReplayCoins => replayCoins;

        public int PaidReplaysPerDay => paidReplaysPerDay;

        public int FoodPrice => foodPrice;

        public System.Collections.Generic.IReadOnlyList<SnackPack> SnackPacks => snackPacks;

        public int StarterFood => starterFood;

        public int MaxFoodPerPurchase => maxFoodPerPurchase;

        public int PetBond => petBond;

        public int PlayBond => playBond;

        public int MealBond => mealBond;

        public int RewardedMealsPerDay => rewardedMealsPerDay;

        public int MaxVisibleCats => maxVisibleCats;

        public int BondLevelCount => bondLevelThresholds.Length;

        /// <summary>The loyalty card a bond level shows, from 0 (New guest) up.</summary>
        public int GetTierIndex(int bondLevel)
        {
            return Mathf.Clamp(bondLevel - 1, 0, loyaltyTierCount - 1);
        }

        /// <summary>Coins a regular at this bond level brings each day; zero for none.</summary>
        public int GetDailyGiftCoins(int bondLevel)
        {
            int tier = GetTierIndex(bondLevel);
            return tier < dailyGiftCoins.Length ? dailyGiftCoins[tier] : 0;
        }

        /// <summary>1-based bond level reached with <paramref name="bondXP"/>.</summary>
        public int GetBondLevel(int bondXP)
        {
            int level = 1;

            for (int i = 1; i < bondLevelThresholds.Length; i++)
            {
                if (bondXP >= bondLevelThresholds[i])
                {
                    level = i + 1;
                }
            }

            return level;
        }

        /// <summary>The loyalty card a bond level earns, such as "Silver", in the chosen language.</summary>
        public string GetLoyaltyTier(int bondLevel)
        {
            return Localization.Get("tier." + Mathf.Clamp(bondLevel - 1, 0, loyaltyTierCount - 1));
        }

        public float GetBondProgress(int bondXP)
        {
            int level = GetBondLevel(bondXP);

            if (level >= bondLevelThresholds.Length)
            {
                return 1f;
            }

            int from = bondLevelThresholds[level - 1];
            int to = bondLevelThresholds[level];
            return Mathf.Clamp01((bondXP - from) / (float)(to - from));
        }
    }
}
