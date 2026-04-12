namespace LegacyRenewalApp
{
    public class RenewalEmailComposer : IRenewalEmailComposer
    {
        public EmailMessage Create(Customer customer, RenewalInvoice invoice, string normalizedPlanCode)
        {
            return new EmailMessage
            {
                Subject = "Subscription renewal invoice",
                Body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}."
            };
        }
    }
}