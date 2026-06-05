using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IVnPayService _vnPayService;

    public PaymentController(IVnPayService vnPayService)
    {
        _vnPayService = vnPayService;
    }

    [HttpPost("create-payment")]
    public IActionResult CreatePayment([FromBody] PaymentRequestDto request)
    {
        var paymentUrl = _vnPayService.CreatePaymentUrl(
            request.OrderNumber,
            request.Amount,
            request.ReturnUrl
        );

        return Ok(new { paymentUrl });
    }

    [HttpGet("callback")]
    public IActionResult PaymentCallback([FromQuery] Dictionary<string, string> response)
    {
        var isValid = _vnPayService.ValidatePaymentResponse(response);

        if (isValid && response["vnp_ResponseCode"] == "00")
        {
            return Ok(new { success = true, message = "Payment successful", transactionId = response["vnp_TransactionNo"] });
        }

        return BadRequest(new { success = false, message = "Payment failed" });
    }
}

public class PaymentRequestDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ReturnUrl { get; set; } = string.Empty;
}
