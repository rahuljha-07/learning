using System;
using System.Collections.Generic;

namespace Statue.Core
{
    [Serializable]
    public sealed class ProgressData
    {
        public const int CurrentVersion = 2;
        public int version = CurrentVersion;
        public int coins;
        public int level;
        public List<string> rewards = new List<string>();
        public List<string> owned = new List<string>();
        public string session;
        public string extension;

        public ProgressData Copy()
        {
            return new ProgressData
            {
                version = version,
                coins = coins,
                level = level,
                rewards = new List<string>(rewards),
                owned = new List<string>(owned),
                session = session,
                extension = extension
            };
        }
    }

    public static class Economy
    {
        public static bool Grant(ProgressData data, string id, int amount)
        {
            if (data?.rewards == null || string.IsNullOrWhiteSpace(id) || amount <= 0 ||
                data.coins < 0 || data.coins > int.MaxValue - amount || data.rewards.Contains(id))
                return false;

            data.rewards.Add(id);
            data.coins += amount;
            return true;
        }

        public static bool Buy(ProgressData data, string sku, int cost)
        {
            if (data?.owned == null || string.IsNullOrWhiteSpace(sku) || cost <= 0 ||
                data.coins < cost || data.owned.Contains(sku))
                return false;

            data.owned.Add(sku);
            data.coins -= cost;
            return true;
        }
    }

    public sealed class EarnableCatalog
    {
        private readonly Dictionary<string, int> costs = new Dictionary<string, int>(StringComparer.Ordinal);

        public EarnableCatalog(IEnumerable<KeyValuePair<string, int>> entries)
        {
            foreach (var entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Key) || entry.Value <= 0)
                    throw new ArgumentException("Each item needs a stable SKU and a positive coin cost.", nameof(entries));

                costs.Add(entry.Key, entry.Value);
            }
        }

        public int Cost(string sku) => costs[sku];

        public bool TryBuy(ProgressData data, string sku) =>
            sku != null && costs.TryGetValue(sku, out var cost) && Economy.Buy(data, sku, cost);
    }
}
