using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendOrderConfirmationEmailAsync(string toEmail, string userName, string orderNumber, decimal totalAmount)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("SmartCommerce", _configuration["EmailSettings:From"]));
        message.To.Add(new MailboxAddress(userName, toEmail));
        message.Subject = $"Order Confirmation - {orderNumber}";

        var builder = new BodyBuilder();
        builder.HtmlBody = $@"
            <h2>Order Confirmation</h2>
            <p>Dear {userName},</p>
            <p>Your order <strong>{orderNumber}</strong> has been confirmed.</p>
            <p>Total Amount: <strong>${totalAmount:F2}</strong></p>
            <p>Thank you for shopping with SmartCommerce!</p>";

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_configuration["EmailSettings:Host"], int.Parse(_configuration["EmailSettings:Port"] ?? "587"), false);
        await client.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("SmartCommerce", _configuration["EmailSettings:From"]));
        message.To.Add(new MailboxAddress("", toEmail));
        message.Subject = "Password Reset Request";

        var builder = new BodyBuilder();
        builder.HtmlBody = $@"
            <h2>Password Reset</h2>
            <p>Click the link below to reset your password:</p>
            <p><a href='{resetLink}'>Reset Password</a></p>
            <p>This link will expire in 24 hours.</p>";

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_configuration["EmailSettings:Host"], int.Parse(_configuration["EmailSettings:Port"] ?? "587"), false);
        await client.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string userName)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("SmartCommerce", _configuration["EmailSettings:From"]));
        message.To.Add(new MailboxAddress(userName, toEmail));
        message.Subject = "Welcome to SmartCommerce";

        var builder = new BodyBuilder();
        builder.HtmlBody = $@"
            <h2>Welcome to SmartCommerce!</h2>
            <p>Dear {userName},</p>
            <p>Thank you for registering with SmartCommerce.</p>
            <p>We're excited to have you with us!</p>";

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_configuration["EmailSettings:Host"], int.Parse(_configuration["EmailSettings:Port"] ?? "587"), false);
        await client.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
