using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class DiscountContext
    {
        public Customer Customer { get; set; } = null!;
        public SubscriptionPlan Plan { get; set; } = null!;
        public decimal BaseAmount { get; set; }
        public int SeatCount { get; set; }
        public bool UseLoyaltyPoints { get; set; }
    }

    public class DiscountResult
    {
        public decimal Amount { get; set; }
        public List<string> Notes { get; } = new List<string>();
    }

    public class PaymentFeeResult
    {
        public decimal Amount { get; set; }
        public string Note { get; set; } = string.Empty;
    }

    public class RenewalPricingResult
    {
        public decimal BaseAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal SubtotalAfterDiscount { get; set; }
        public decimal SupportFee { get; set; }
        public decimal PaymentFee { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class EmailMessage
    {
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}