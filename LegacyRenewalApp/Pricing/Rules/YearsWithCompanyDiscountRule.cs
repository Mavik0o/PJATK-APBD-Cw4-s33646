namespace LegacyRenewalApp
{
    public class YearsWithCompanyDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(DiscountContext context)
        {
            var result = new DiscountResult();

            if (context.Customer.YearsWithCompany >= 5)
            {
                result.Amount += context.BaseAmount * 0.07m;
                result.Notes.Add("long-term loyalty discount; ");
            }
            else if (context.Customer.YearsWithCompany >= 2)
            {
                result.Amount += context.BaseAmount * 0.03m;
                result.Notes.Add("basic loyalty discount; ");
            }

            return result;
        }
    }
}