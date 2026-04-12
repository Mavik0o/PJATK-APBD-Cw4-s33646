namespace LegacyRenewalApp
{
    public interface IDiscountRule
    {
        DiscountResult Apply(DiscountContext context);
    }
}