using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LegacyRenewalApp
{
    public class RenewalPricingCalculator : IRenewalPricingCalculator
    {
        private readonly IEnumerable<IDiscountRule> _discountRules;
        private readonly IEnumerable<IPaymentFeePolicy> _paymentFeePolicies;
        private readonly ITaxRatePolicy _taxRatePolicy;

        public RenewalPricingCalculator(
            IEnumerable<IDiscountRule> discountRules,
            IEnumerable<IPaymentFeePolicy> paymentFeePolicies,
            ITaxRatePolicy taxRatePolicy)
        {
            _discountRules = discountRules;
            _paymentFeePolicies = paymentFeePolicies;
            _taxRatePolicy = taxRatePolicy;
        }

        public RenewalPricingResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            var context = new DiscountContext
            {
                Customer = customer,
                Plan = plan,
                BaseAmount = baseAmount,
                SeatCount = seatCount,
                UseLoyaltyPoints = useLoyaltyPoints
            };

            decimal discountAmount = 0m;
            var notes = new StringBuilder();

            foreach (var rule in _discountRules)
            {
                var result = rule.Apply(context);
                discountAmount += result.Amount;

                foreach (var note in result.Notes)
                {
                    notes.Append(note);
                }
            }

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes.Append("minimum discounted subtotal applied; ");
            }

            decimal supportFee = 0m;
            if (includePremiumSupport)
            {
                if (normalizedPlanCode == "START")
                    supportFee = 250m;
                else if (normalizedPlanCode == "PRO")
                    supportFee = 400m;
                else if (normalizedPlanCode == "ENTERPRISE")
                    supportFee = 700m;

                notes.Append("premium support included; ");
            }

            decimal amountBeforePaymentFee = subtotalAfterDiscount + supportFee;

            var paymentPolicy = _paymentFeePolicies.FirstOrDefault(x => x.CanHandle(normalizedPaymentMethod));
            if (paymentPolicy == null)
            {
                throw new ArgumentException("Unsupported payment method");
            }

            var paymentFeeResult = paymentPolicy.Calculate(amountBeforePaymentFee);
            decimal paymentFee = paymentFeeResult.Amount;
            notes.Append(paymentFeeResult.Note);

            decimal taxRate = _taxRatePolicy.GetTaxRate(customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes.Append("minimum invoice amount applied; ");
            }

            return new RenewalPricingResult
            {
                BaseAmount = baseAmount,
                DiscountAmount = discountAmount,
                SubtotalAfterDiscount = subtotalAfterDiscount,
                SupportFee = supportFee,
                PaymentFee = paymentFee,
                TaxAmount = taxAmount,
                FinalAmount = finalAmount,
                Notes = notes.ToString().Trim()
            };
        }
    }
}