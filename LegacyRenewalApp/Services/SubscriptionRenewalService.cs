using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IInputValidator _validator;
        private readonly IRenewalPricingCalculator _pricingCalculator;
        private readonly IRenewalInvoiceFactory _invoiceFactory;
        private readonly IBillingGateway _billingGateway;
        private readonly IRenewalEmailComposer _emailComposer;

        public SubscriptionRenewalService()
            : this(
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                new InputValidator(),
                CreatePricingCalculator(),
                new RenewalInvoiceFactory(),
                new LegacyBillingGatewayAdapter(),
                new RenewalEmailComposer())
        {
        }

        public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IInputValidator validator,
            IRenewalPricingCalculator pricingCalculator,
            IRenewalInvoiceFactory invoiceFactory,
            IBillingGateway billingGateway,
            IRenewalEmailComposer emailComposer)
        {
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _validator = validator;
            _pricingCalculator = pricingCalculator;
            _invoiceFactory = invoiceFactory;
            _billingGateway = billingGateway;
            _emailComposer = emailComposer;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            _validator.Validate(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            var pricing = _pricingCalculator.Calculate(
                customer,
                plan,
                seatCount,
                normalizedPlanCode,
                normalizedPaymentMethod,
                includePremiumSupport,
                useLoyaltyPoints);

            var invoice = _invoiceFactory.Create(
                customer,
                normalizedPlanCode,
                normalizedPaymentMethod,
                seatCount,
                pricing);

            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                var email = _emailComposer.Create(customer, invoice, normalizedPlanCode);
                _billingGateway.SendEmail(customer.Email, email.Subject, email.Body);
            }

            return invoice;
        }

        private static IRenewalPricingCalculator CreatePricingCalculator()
        {
            var discountRules = new List<IDiscountRule>
            {
                new SegmentDiscountRule(),
                new YearsWithCompanyDiscountRule(),
                new SeatCountDiscountRule(),
                new LoyaltyPointsDiscountRule()
            };

            var paymentPolicies = new List<IPaymentFeePolicy>
            {
                new CardPaymentFeePolicy(),
                new BankTransferPaymentFeePolicy(),
                new PaypalPaymentFeePolicy(),
                new InvoicePaymentFeePolicy()
            };

            return new RenewalPricingCalculator(
                discountRules,
                paymentPolicies,
                new CountryTaxRatePolicy());
        }
    }
}