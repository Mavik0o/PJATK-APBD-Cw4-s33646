namespace LegacyRenewalApp
{
    public class SeatCountDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(DiscountContext context)
        {
            var result = new DiscountResult();

            if (context.SeatCount >= 50)
            {
                result.Amount += context.BaseAmount * 0.12m;
                result.Notes.Add("large team discount; ");
            }
            else if (context.SeatCount >= 20)
            {
                result.Amount += context.BaseAmount * 0.08m;
                result.Notes.Add("medium team discount; ");
            }
            else if (context.SeatCount >= 10)
            {
                result.Amount += context.BaseAmount * 0.04m;
                result.Notes.Add("small team discount; ");
            }

            return result;
        }
    }
}