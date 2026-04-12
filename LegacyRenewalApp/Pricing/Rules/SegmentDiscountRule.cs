namespace LegacyRenewalApp
{
    public class SegmentDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(DiscountContext context)
        {
            var result = new DiscountResult();

            if (context.Customer.Segment == "Silver")
            {
                result.Amount += context.BaseAmount * 0.05m;
                result.Notes.Add("silver discount; ");
            }
            else if (context.Customer.Segment == "Gold")
            {
                result.Amount += context.BaseAmount * 0.10m;
                result.Notes.Add("gold discount; ");
            }
            else if (context.Customer.Segment == "Platinum")
            {
                result.Amount += context.BaseAmount * 0.15m;
                result.Notes.Add("platinum discount; ");
            }
            else if (context.Customer.Segment == "Education" && context.Plan.IsEducationEligible)
            {
                result.Amount += context.BaseAmount * 0.20m;
                result.Notes.Add("education discount; ");
            }

            return result;
        }
    }
}