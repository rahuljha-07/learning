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

    public sealed class DisabledPurchases : IPurchases
    {
        public bool Available => false;
        public PurchaseStatus Purchase(string sku, string transactionId) => PurchaseStatus.Unavailable;
    }
}
