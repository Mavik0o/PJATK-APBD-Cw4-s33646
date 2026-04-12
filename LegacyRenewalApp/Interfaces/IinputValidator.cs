namespace LegacyRenewalApp
{
    public interface IInputValidator
    {
        void Validate(int customerId, string planCode, int seatCount, string paymentMethod);
    }

}