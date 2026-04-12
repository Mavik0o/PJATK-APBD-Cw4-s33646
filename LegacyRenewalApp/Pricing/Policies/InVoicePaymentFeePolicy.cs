namespace LegacyRenewalApp
{
    public class InvoicePaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "INVOICE";

        public PaymentFeeResult Calculate(decimal amountBeforePaymentFee)
        {
            return new PaymentFeeResult
            {
                Amount = 0m,
                Note = "invoice payment; "
            };
        }
    }
}