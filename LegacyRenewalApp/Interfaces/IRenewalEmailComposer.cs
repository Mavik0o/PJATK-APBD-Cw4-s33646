namespace LegacyRenewalApp;

public interface IRenewalEmailComposer
{
    
    public interface IRenewalEmailComposer
    {
        EmailMessage Create(Customer customer, RenewalInvoice invoice, string normalizedPlanCode);
    }
}