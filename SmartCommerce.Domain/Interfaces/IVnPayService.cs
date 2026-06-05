namespace SmartCommerce.Domain.Interfaces;

public interface IVnPayService
{
    string CreatePaymentUrl(string orderNumber, decimal amount, string returnUrl);
    bool ValidatePaymentResponse(Dictionary<string, string> response);
}
