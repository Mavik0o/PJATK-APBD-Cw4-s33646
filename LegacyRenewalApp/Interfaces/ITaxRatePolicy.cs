namespace LegacyRenewalApp;

    public interface ITaxRatePolicy
    {
        decimal GetTaxRate(string country);
    }
    