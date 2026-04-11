using System;
using System.Diagnostics;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        
        private readonly CustomerRepository _customerRepository = new CustomerRepository();
        private readonly SubscriptionPlanRepository _planRepository = new SubscriptionPlanRepository();
        private readonly DiscountCalc _discountCalc = new DiscountCalc();
        private readonly IInvoiceService  _invoiceService = new InvoiceService();
        
        public SubscriptionRenewalService() : this(
            new CustomerRepository(), 
            new SubscriptionPlanRepository(), 
            new DiscountCalc(), 
            new InvoiceService()) 
        {
        }

        public SubscriptionRenewalService(CustomerRepository customerRepository,
            SubscriptionPlanRepository planRepository,
            DiscountCalc discountCalc,
            IInvoiceService invoiceService
        )
        {
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _discountCalc = discountCalc;
            _invoiceService = invoiceService;
        }
        
        
        
        
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            
            
            // if (customerId <= 0)
            // {
            //     throw new ArgumentException("Customer id must be positive");
            // }
            //
            // if (string.IsNullOrWhiteSpace(planCode))
            // {
            //     throw new ArgumentException("Plan code is required");
            // }
            //
            // if (seatCount <= 0)
            // {
            //     throw new ArgumentException("Seat count must be positive");
            // }
            //
            // if (string.IsNullOrWhiteSpace(paymentMethod))
            // {
            //     throw new ArgumentException("Payment method is required");
            // }
            //
            // string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            // string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            //
            // var customerRepository = new CustomerRepository();
            // var planRepository = new SubscriptionPlanRepository();
            //
            // var customer = customerRepository.GetById(customerId);
            // var plan = planRepository.GetByCode(normalizedPlanCode);
            //
            // if (!customer.IsActive)
            // {
            //     throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            // }
            //
            // decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            // decimal discountAmount = 0m;
            // string notes = string.Empty;
            //
            // if (customer.Segment == "Silver")
            // {
            //     discountAmount += baseAmount * 0.05m;
            //     notes += "silver discount; ";
            // }
            // else if (customer.Segment == "Gold")
            // {
            //     discountAmount += baseAmount * 0.10m;
            //     notes += "gold discount; ";
            // }
            // else if (customer.Segment == "Platinum")
            // {
            //     discountAmount += baseAmount * 0.15m;
            //     notes += "platinum discount; ";
            // }
            // else if (customer.Segment == "Education" && plan.IsEducationEligible)
            // {
            //     discountAmount += baseAmount * 0.20m;
            //     notes += "education discount; ";
            // }
            //
            // if (customer.YearsWithCompany >= 5)
            // {
            //     discountAmount += baseAmount * 0.07m;
            //     notes += "long-term loyalty discount; ";
            // }
            // else if (customer.YearsWithCompany >= 2)
            // {
            //     discountAmount += baseAmount * 0.03m;
            //     notes += "basic loyalty discount; ";
            // }
            //
            // if (seatCount >= 50)
            // {
            //     discountAmount += baseAmount * 0.12m;
            //     notes += "large team discount; ";
            // }
            // else if (seatCount >= 20)
            // {
            //     discountAmount += baseAmount * 0.08m;
            //     notes += "medium team discount; ";
            // }
            // else if (seatCount >= 10)
            // {
            //     discountAmount += baseAmount * 0.04m;
            //     notes += "small team discount; ";
            // }
            //
            // if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
            // {
            //     int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
            //     discountAmount += pointsToUse;
            //     notes += $"loyalty points used: {pointsToUse}; ";
            // }
            //
            // decimal subtotalAfterDiscount = baseAmount - discountAmount;
            // if (subtotalAfterDiscount < 300m)
            // {
            //     subtotalAfterDiscount = 300m;
            //     notes += "minimum discounted subtotal applied; ";
            // }
            //
            // decimal supportFee = 0m;
            // if (includePremiumSupport)
            // {
            //     if (normalizedPlanCode == "START")
            //     {
            //         supportFee = 250m;
            //     }
            //     else if (normalizedPlanCode == "PRO")
            //     {
            //         supportFee = 400m;
            //     }
            //     else if (normalizedPlanCode == "ENTERPRISE")
            //     {
            //         supportFee = 700m;
            //     }
            //
            //     notes += "premium support included; ";
            // }
            //
            // decimal paymentFee = 0m;
            // if (normalizedPaymentMethod == "CARD")
            // {
            //     paymentFee = (subtotalAfterDiscount + supportFee) * 0.02m;
            //     notes += "card payment fee; ";
            // }
            // else if (normalizedPaymentMethod == "BANK_TRANSFER")
            // {
            //     paymentFee = (subtotalAfterDiscount + supportFee) * 0.01m;
            //     notes += "bank transfer fee; ";
            // }
            // else if (normalizedPaymentMethod == "PAYPAL")
            // {
            //     paymentFee = (subtotalAfterDiscount + supportFee) * 0.035m;
            //     notes += "paypal fee; ";
            // }
            // else if (normalizedPaymentMethod == "INVOICE")
            // {
            //     paymentFee = 0m;
            //     notes += "invoice payment; ";
            // }
            // else
            // {
            //     throw new ArgumentException("Unsupported payment method");
            // }
            //
            // decimal taxRate = 0.20m;
            // if (customer.Country == "Poland")
            // {
            //     taxRate = 0.23m;
            // }
            // else if (customer.Country == "Germany")
            // {
            //     taxRate = 0.19m;
            // }
            // else if (customer.Country == "Czech Republic")
            // {
            //     taxRate = 0.21m;
            // }
            // else if (customer.Country == "Norway")
            // {
            //     taxRate = 0.25m;
            // }
            //
            // decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            // decimal taxAmount = taxBase * taxRate;
            // decimal finalAmount = taxBase + taxAmount;
            //
            // if (finalAmount < 500m)
            // {
            //     finalAmount = 500m;
            //     notes += "minimum invoice amount applied; ";
            // }

            // var invoice = new RenewalInvoice
            // {
            //     InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
            //     CustomerName = customer.FullName,
            //     PlanCode = normalizedPlanCode,
            //     PaymentMethod = normalizedPaymentMethod,
            //     SeatCount = seatCount,
            //     BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
            //     DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
            //     SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
            //     PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
            //     TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
            //     FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
            //     Notes = notes.Trim(),
            //     GeneratedAt = DateTime.UtcNow
            // };
            //
            // LegacyBillingGateway.SaveInvoice(invoice);
            //
            // if (!string.IsNullOrWhiteSpace(customer.Email))
            // {
            //     string subject = "Subscription renewal invoice";
            //     string body =
            //         $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
            //         $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";
            //
            //     LegacyBillingGateway.SendEmail(customer.Email, subject, body);
            // }
            //
            // return invoice;
            
            
            // Validation
            ValidateInput(customerId, planCode, seatCount, paymentMethod);

            // Data 
            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(planCode.Trim().ToUpperInvariant());

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            // Calculation 
            string notes = string.Empty;
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            // iscountCalc
            var discountResult = _discountCalc.CalculateDiscount(customer, plan, seatCount, baseAmount, useLoyaltyPoints);
            decimal subtotal = baseAmount - discountResult.Amount;
            notes += discountResult.Notes;

            if (subtotal < 300m)
            {
                subtotal = 300m;
                notes += "minimum discounted subtotal applied; ";
            }

            // Fees and Taxes
            decimal supportFee = CalculateSupportFee(plan.Code, includePremiumSupport, ref notes);
            decimal paymentFee = CalculatePaymentFee(paymentMethod, subtotal + supportFee, ref notes);
            
            decimal taxRate = GetTaxRate(customer.Country);
            decimal taxAmount = (subtotal + supportFee + paymentFee) * taxRate;
            
            decimal finalAmount = subtotal + supportFee + paymentFee + taxAmount;
            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            // Object Creation
            var invoice = CreateInvoiceObject(
                customer, plan.Code, seatCount, paymentMethod, 
                baseAmount, discountResult.Amount, supportFee, 
                paymentFee, taxAmount, finalAmount, notes);

            // External Actions
            _invoiceService.Save(invoice);
            _invoiceService.SendNotification(customer.Email, customer.FullName, plan.Code, invoice.FinalAmount);

            return invoice;
            
            
        }
        private void ValidateInput(int id, string plan, int seats, string method)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Customer id must be postivive");
            }

            if (string.IsNullOrWhiteSpace(plan))
            {
                throw new ArgumentException("Plan name must not be empty");
                
            }

            if (seats <= 0)
            {
                throw new ArgumentException("Seats must be postivive");
            }

            if (string.IsNullOrWhiteSpace(method))
            {
                throw new ArgumentException("Method name must not be empty");
            }
        }

        private decimal CalculateSupportFee(string planCode, bool include, ref string notes)
        {
            if (!include) return 0m;
            notes += "premium support included; ";
            return planCode switch
            {
                "START" => 250m,
                "PRO" => 400m,
                "ENTERPRISE" => 700m,
                _ => 0m
            };
        }

        private decimal CalculatePaymentFee(string method, decimal total, ref string notes)
        {
            string m = method.Trim().ToUpperInvariant();
            decimal rate = m switch
            {
                "CARD" => 0.02m,
                "BANK_TRANSFER" => 0.01m,
                "PAYPAL" => 0.035m,
                "INVOICE" => 0m,
                _ => throw new ArgumentException($"Method {m} is not valid")
            };
            notes += m switch { "CARD" => "card payment fee; ", "BANK_TRANSFER" => "bank transfer fee; ", 
                "PAYPAL" => "paypal fee; ", "INVOICE" => "invoice payment; ", _ => "" };
            return total * rate;
        }

        private void SendEmail(Customer customer, RenewalInvoice invoice)
        {
            if (string.IsNullOrEmpty(customer.Email))
            {
                return;
            }

            string subject = "Subscription renewal invoice";
            string body = $"Hello {customer.FullName}, your renewal for plan {invoice.PlanCode} has been prepared.";
            LegacyBillingGateway.SendEmail(customer.Email, subject, body);
        }

        private RenewalInvoice CreateInvoiceObject(Customer c, string p, int s, string m, decimal b, decimal d, decimal sup, decimal pay, decimal tax, decimal fin, string notes) {
            return new RenewalInvoice {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{c.Id}-{p}",
                CustomerName = c.FullName, PlanCode = p, PaymentMethod = m.Trim().ToUpperInvariant(), SeatCount = s,
                BaseAmount = Math.Round(b, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(d, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(sup, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(pay, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(tax, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(fin, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(), GeneratedAt = DateTime.UtcNow
            };
        }

        private decimal GetTaxRate(string country)
        {
            return country switch
            {
                "Poland" => 0.23m, 
                "Germany" => 0.19m, 
                "Czech Republic" => 0.21m, 
                "Norway" => 0.25m, 
                _ => 0.20m
            };
        }
    }
}
