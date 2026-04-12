namespace LegacyRenewalApp
{
    public class CardPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "CARD";

        public PaymentFeeResult Calculate(decimal amountBeforePaymentFee)
        {
            return new PaymentFeeResult
            {
                Amount = amountBeforePaymentFee * 0.02m,
                Note = "card payment fee; "
            };
        }
    }
}