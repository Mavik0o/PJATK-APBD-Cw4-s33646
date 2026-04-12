namespace LegacyRenewalApp;

public interface IRenewalInvoiceFactory
{
    public interface IRenewalInvoiceFactory
    {
        RenewalInvoice Create(
            Customer customer,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            int seatCount,
            RenewalPricingResult pricing);
    }

}