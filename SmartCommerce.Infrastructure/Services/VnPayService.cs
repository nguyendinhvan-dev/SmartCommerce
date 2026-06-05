using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Infrastructure.Services;

public class VnPayService : IVnPayService
{
    private readonly IConfiguration _configuration;

    public VnPayService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string CreatePaymentUrl(string orderNumber, decimal amount, string returnUrl)
    {
        var tmnCode = _configuration["VnPay:TmnCode"];
        var hashSecret = _configuration["VnPay:HashSecret"];
        var payUrl = _configuration["VnPay:PayUrl"];

        var tick = DateTime.Now.Ticks.ToString();
        var vnpay = new VnPayLibrary();

        vnpay.AddRequestData("vnp_Version", "2.1.0");
        vnpay.AddRequestData("vnp_Command", "pay");
        vnpay.AddRequestData("vnp_TmnCode", tmnCode);
        vnpay.AddRequestData("vnp_Amount", ((long)(amount * 100)).ToString());
        vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
        vnpay.AddRequestData("vnp_CurrCode", "VND");
        vnpay.AddRequestData("vnp_IpAddr", "127.0.0.1");
        vnpay.AddRequestData("vnp_Locale", "vn");
        vnpay.AddRequestData("vnp_OrderInfo", $"Payment for order {orderNumber}");
        vnpay.AddRequestData("vnp_OrderType", "other");
        vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
        vnpay.AddRequestData("vnp_TxnRef", orderNumber);

        var paymentUrl = vnpay.CreateRequestUrl(payUrl, hashSecret);
        return paymentUrl;
    }

    public bool ValidatePaymentResponse(Dictionary<string, string> response)
    {
        var hashSecret = _configuration["VnPay:HashSecret"];
        var vnpay = new VnPayLibrary();

        foreach (var kvp in response)
        {
            if (!string.IsNullOrEmpty(kvp.Key) && kvp.Key.StartsWith("vnp_"))
            {
                vnpay.AddResponseData(kvp.Key, kvp.Value);
            }
        }

        var vnpSecureHash = response["vnp_SecureHash"];
        var checkSum = vnpay.CreateResponseData(hashSecret);

        return checkSum.Equals(vnpSecureHash, StringComparison.InvariantCultureIgnoreCase);
    }
}

public class VnPayLibrary
{
    private readonly SortedList<string, string> _requestData = new();
    private readonly SortedList<string, string> _responseData = new();

    public void AddRequestData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _requestData.Add(key, value);
        }
    }

    public void AddResponseData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _responseData.Add(key, value);
        }
    }

    public string CreateRequestUrl(string baseUrl, string hashSecret)
    {
        var data = new StringBuilder();
        foreach (var kvp in _requestData)
        {
            if (data.Length > 0)
            {
                data.Append("&");
            }
            data.Append($"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}");
        }

        var secureHash = HmacSHA512(hashSecret, data.ToString());
        data.Append($"&vnp_SecureHash={secureHash}");

        return $"{baseUrl}?{data}";
    }

    public string CreateResponseData(string hashSecret)
    {
        var data = new StringBuilder();
        foreach (var kvp in _responseData)
        {
            if (!string.IsNullOrEmpty(kvp.Key) && kvp.Key != "vnp_SecureHash" && kvp.Key != "vnp_SecureHashType")
            {
                if (data.Length > 0)
                {
                    data.Append("&");
                }
                data.Append($"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}");
            }
        }

        var secureHash = HmacSHA512(hashSecret, data.ToString());
        return secureHash;
    }

    private string HmacSHA512(string key, string inputData)
    {
        var hash = new StringBuilder();
        var keyBytes = Encoding.UTF8.GetBytes(key);
        var inputBytes = Encoding.UTF8.GetBytes(inputData);

        using var hmac = new HMACSHA512(keyBytes);
        var hashValue = hmac.ComputeHash(inputBytes);

        foreach (var b in hashValue)
        {
            hash.Append(b.ToString("x2"));
        }

        return hash.ToString();
    }
}
