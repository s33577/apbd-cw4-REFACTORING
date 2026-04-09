namespace LegacyRenewalApp;

public class InvoiceService : IInvoiceService 
{
    public void Save(RenewalInvoice renewalInvoice)
    {
        LegacyBillingGateway.SaveInvoice(renewalInvoice);
    }

    public void SendNotification(string email, string name, string plan, decimal amount)
    {
        if (string.IsNullOrEmpty(email))
        {
            return;
        }

        string subject = "Subscription renewal invoice";
        string body = $"Hello {name}, your renewal for plan {plan}. Amount: {amount}.";
        LegacyBillingGateway.SendEmail(email, subject, body);
    }
}