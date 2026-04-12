namespace LegacyRenewalApp
{
    public class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(DiscountContext context)
        {
            var result = new DiscountResult();

            if (context.UseLoyaltyPoints && context.Customer.LoyaltyPoints > 0)
            {
                int pointsToUse = context.Customer.LoyaltyPoints > 200
                    ? 200
                    : context.Customer.LoyaltyPoints;

                result.Amount += pointsToUse;
                result.Notes.Add($"loyalty points used: {pointsToUse}; ");
            }

            return result;
        }
    }
}