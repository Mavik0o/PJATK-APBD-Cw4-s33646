namespace LegacyRenewalApp;

public interface IRenewalPricingCalculator
{
    public interface IRenewalPricingCalculator
    {
        RenewalPricingResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints);
    }

}