namespace LegacyRenewalApp;

public interface IInvoiceService
{
    void Save(RenewalInvoice renewalInvoice);
    void SendNotification(string email, string name, string plan, decimal amount);
    
    
}