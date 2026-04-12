namespace LegacyRenewalApp
{
    public class BankTransferPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "BANK_TRANSFER";

        public PaymentFeeResult Calculate(decimal amountBeforePaymentFee)
        {
            return new PaymentFeeResult
            {
                Amount = amountBeforePaymentFee * 0.01m,
                Note = "bank transfer fee; "
            };
        }
    }
}