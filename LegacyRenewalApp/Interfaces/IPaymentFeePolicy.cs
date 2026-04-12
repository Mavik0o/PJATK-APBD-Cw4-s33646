namespace LegacyRenewalApp;

public interface IPaymentFeePolicy
{
    public interface IPaymentFeePolicy
    {
        bool CanHandle(string paymentMethod);
        PaymentFeeResult Calculate(decimal amountBeforePaymentFee);
    }
}