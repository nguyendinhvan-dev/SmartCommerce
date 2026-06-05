namespace SmartCommerce.Domain.Interfaces;

public interface IEmailService
{
    Task SendOrderConfirmationEmailAsync(string toEmail, string userName, string orderNumber, decimal totalAmount);
    Task SendPasswordResetEmailAsync(string toEmail, string resetLink);
    Task SendWelcomeEmailAsync(string toEmail, string userName);
}
