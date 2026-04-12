namespace LegacyRenewalApp
{
    public class PaypalPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "PAYPAL";

        public PaymentFeeResult Calculate(decimal amountBeforePaymentFee)
        {
            return new PaymentFeeResult
            {
                Amount = amountBeforePaymentFee * 0.035m,
                Note = "paypal fee; "
            };
        }
    }
}