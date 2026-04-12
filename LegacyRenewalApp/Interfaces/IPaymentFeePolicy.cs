namespace LegacyRenewalApp;

    public interface IPaymentFeePolicy
    {
        bool CanHandle(string paymentMethod);
        PaymentFeeResult Calculate(decimal amountBeforePaymentFee);
    }
