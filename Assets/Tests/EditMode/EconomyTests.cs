using System;
using System.Collections.Generic;
using NUnit.Framework;
using Statue.Core;

public class EconomyTests
{
    private readonly EarnableCatalog catalog = new EarnableCatalog(new Dictionary<string, int> { ["coral"] = 20 });

    [Test]
    public void OwnershipUsesCatalogCostAndNeverOverdraws()
    {
        var progress = new ProgressData { coins = 19 };
        Assert.IsFalse(catalog.TryBuy(progress, "coral"));
        Assert.IsTrue(Economy.Grant(progress, "level:one", 10));
        Assert.IsFalse(catalog.TryBuy(progress, "unknown"));
        Assert.IsTrue(catalog.TryBuy(progress, "coral"));
        Assert.IsFalse(catalog.TryBuy(progress, "coral"));
        Assert.AreEqual(9, progress.coins);
        CollectionAssert.AreEqual(new[] { "coral" }, progress.owned);
    }

    [Test]
    public void InvalidAmountsAndOverflowLeaveLedgerIntact()
    {
        var progress = new ProgressData { coins = int.MaxValue };
        Assert.IsFalse(Economy.Grant(progress, "reward", 10));
        Assert.IsFalse(Economy.Grant(progress, "reward", 0));
        Assert.IsFalse(Economy.Grant(progress, " ", 10));
        Assert.IsFalse(Economy.Buy(progress, "coral", -10));
        Assert.AreEqual(int.MaxValue, progress.coins);
        Assert.IsEmpty(progress.owned);
        Assert.IsEmpty(progress.rewards);
    }

    [Test]
    public void MockCanResolvePendingAndRestoreOnlySuccessfulItems()
    {
        var service = new MockPurchases { Next = PurchaseStatus.Pending };
        IEntitlementRestore entitlements = service;
        Assert.AreEqual(PurchaseStatus.Pending, service.Purchase("coral", "tx1"));
        var pending = entitlements.Restore();
        Assert.AreEqual(PurchaseStatus.Success, pending.Status);
        Assert.IsEmpty(pending.OwnedSkus);
        service.Next = PurchaseStatus.Success;
        Assert.AreEqual(PurchaseStatus.Failed, service.Purchase("shell", "tx1"));
        Assert.AreEqual(PurchaseStatus.Success, service.Purchase("coral", "tx1"));
        service.Next = PurchaseStatus.Cancelled;
        Assert.AreEqual(PurchaseStatus.Success, service.Purchase("coral", "tx1"));
        Assert.AreEqual(PurchaseStatus.Cancelled, service.Purchase("shell", "tx2"));
        service.Next = PurchaseStatus.Failed;
        Assert.AreEqual(PurchaseStatus.Failed, service.Purchase("kelp", "tx3"));
        service.Next = PurchaseStatus.Success;
        Assert.AreEqual(PurchaseStatus.Cancelled, service.Purchase("shell", "tx2"));
        Assert.AreEqual(PurchaseStatus.Failed, service.Purchase("kelp", "tx3"));
        Assert.AreEqual(PurchaseStatus.Success, service.Purchase("coral", "tx4"));
        var restored = entitlements.Restore();
        Assert.AreEqual(PurchaseStatus.Success, restored.Status);
        CollectionAssert.AreEqual(new[] { "coral" }, restored.OwnedSkus);
    }

    [Test]
    public void RestoreSnapshotsValidOwnedSkusInStableOrder()
    {
        var skus = new List<string> { "kelp", "coral", "kelp", null, " " };
        var result = new EntitlementRestoreResult(PurchaseStatus.Success, skus);
        skus.Clear();

        CollectionAssert.AreEqual(new[] { "coral", "kelp" }, result.OwnedSkus);
        Assert.Throws<NotSupportedException>(() => ((IList<string>)result.OwnedSkus)[0] = "shell");
    }

    [TestCase(PurchaseStatus.Pending)]
    [TestCase(PurchaseStatus.Failed)]
    [TestCase(PurchaseStatus.Cancelled)]
    [TestCase(PurchaseStatus.Unavailable)]
    public void IncompleteRestoreReturnsItsStatusAndAnEmptySnapshot(PurchaseStatus status)
    {
        var result = new EntitlementRestoreResult(status, new[] { "coral" });

        Assert.AreEqual(status, result.Status);
        Assert.IsEmpty(result.OwnedSkus);
    }

    [Test]
    public void DisabledServicesIgnoreValidAndInvalidRequests()
    {
        Assert.IsFalse(new DisabledAds().Available);
        var service = new DisabledPurchases();
        Assert.IsFalse(service.Available);
        Assert.AreEqual(PurchaseStatus.Unavailable, service.Purchase("coral", "tx"));
        Assert.AreEqual(PurchaseStatus.Unavailable, service.Purchase(null, null));
        var restore = ((IEntitlementRestore)service).Restore();
        Assert.AreEqual(PurchaseStatus.Unavailable, restore.Status);
        Assert.IsEmpty(restore.OwnedSkus);
        Assert.DoesNotThrow(() => new NoAnalytics().Track("first_open"));
    }
}
