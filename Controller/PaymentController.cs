using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailWayManager.Interface;
using RailWayManager.Dtos;

namespace RailWayManager.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        
        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        
        [HttpGet("GetPaymentById/{id}")]
        [Authorize]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null)
                return NotFound("Payment not found");
            return Ok(payment);
        }
        

        [HttpGet("GetAllPayments")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }
        
        // Endpoint to complete payment and finalize booking.
        [HttpPost("CompletePayment")]
        [Authorize]
        public async Task<IActionResult> CompletePayment([FromBody] PaymentDto paymentDto)
        {
            var response = await _paymentService.CompletePaymentAsync(paymentDto);
            if (!response.IsSuccess)
            {
                return BadRequest(new { Message = response.Message });
            }
            return Ok(response.booking);
        }
    }
}
