using System;
using System.Collections.Generic;
using System.Linq;

namespace Statue.Core
{
    public interface IAnalytics
    {
        void Track(string eventName, string detail = "");
    }

    public sealed class NoAnalytics : IAnalytics
    {
        public void Track(string eventName, string detail = "") { }
    }

    public interface IAds
    {
        bool Available { get; }
    }

    public sealed class DisabledAds : IAds
    {
        public bool Available => false;
    }

    public enum PurchaseStatus { Success, Failed, Cancelled, Pending, Unavailable }

    public interface IPurchases
    {
        bool Available { get; }
        PurchaseStatus Purchase(string sku, string transactionId);
    }

    public interface IEntitlementRestore
    {
        EntitlementRestoreResult Restore();
    }

    public sealed class EntitlementRestoreResult
    {
        public PurchaseStatus Status { get; }
        public IReadOnlyList<string> OwnedSkus { get; }

        public EntitlementRestoreResult(PurchaseStatus status, IEnumerable<string> ownedSkus = null)
        {
            Status = status;
            OwnedSkus = status == PurchaseStatus.Success && ownedSkus != null
                ? Array.AsReadOnly(ownedSkus.Where(sku => !string.IsNullOrWhiteSpace(sku))
                    .Distinct(StringComparer.Ordinal).OrderBy(sku => sku, StringComparer.Ordinal).ToArray())
                : Array.Empty<string>();
        }
    }

    public sealed class DisabledPurchases : IPurchases, IEntitlementRestore
    {
        public bool Available => false;
        public PurchaseStatus Purchase(string sku, string transactionId) => PurchaseStatus.Unavailable;
        public EntitlementRestoreResult Restore() => new EntitlementRestoreResult(PurchaseStatus.Unavailable);
    }
}
