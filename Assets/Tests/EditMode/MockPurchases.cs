using System;
using System.Collections.Generic;
using System.Linq;
using Statue.Core;

// Compiled only in the Editor test assembly. Restores the in-memory fixture ledger.
internal sealed class MockPurchases : IPurchases
{
    private readonly Dictionary<string, (string Sku, PurchaseStatus Status)> results =
        new Dictionary<string, (string Sku, PurchaseStatus Status)>(StringComparer.Ordinal);

    public bool Available => true;
    public PurchaseStatus Next { get; set; } = PurchaseStatus.Success;

    public PurchaseStatus Purchase(string sku, string transactionId)
    {
        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(transactionId))
            return PurchaseStatus.Failed;

        if (results.TryGetValue(transactionId, out var previous))
        {
            if (previous.Sku != sku)
                return PurchaseStatus.Failed;
            if (previous.Status != PurchaseStatus.Pending)
                return previous.Status;
        }

        results[transactionId] = (sku, Next);
        return Next;
    }

    public string[] Restore() => results.Values
        .Where(result => result.Status == PurchaseStatus.Success)
        .Select(result => result.Sku)
        .Distinct(StringComparer.Ordinal)
        .OrderBy(sku => sku, StringComparer.Ordinal)
        .ToArray();
}
