using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailWayManager.Dtos;
using RailWayManager.Interface;

namespace RailWayManager.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        
        [HttpPost("BookTicket")]
        public async Task<IActionResult> BookTicket([FromBody] BookingDto bookingDto)
        {
            try
            {
                var booking = await _bookingService.CreateBookingAsync(bookingDto);
                return Ok(new
                {
                    Message = "Proceed to add passengers for the booking group id, then complete payment.",
                    PaymentId = booking.Payment.PaymentId,
                    TotalFare = booking.TotalFare,
                    PassengerGroupId = booking.BookingId,
                    RequiredSeats = booking.RequiredSeats
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        
        [HttpGet("EvaluateBooking/{paymentId}")]
        public async Task<IActionResult> EvaluateBooking(int paymentId)
        {
            try
            {
                var booking = await _bookingService.EvaluateBookingAsync(paymentId);
                return Ok(booking);
            }
            catch(System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        
        [HttpGet("SearchByPNR/{pnr}")]
        public async Task<IActionResult> SearchByPNR(string pnr)
        {
            if (string.IsNullOrWhiteSpace(pnr))
                return BadRequest(new { Message = "PNR must be provided." });
            var booking = await _bookingService.GetBookingByPNRAsync(pnr);
            if (booking == null)
                return NotFound("PNR is not found.");
            return Ok(booking);
        }
        
        [HttpPost("CancelBooking/{bookingId}")]
        public async Task<IActionResult> CancelBooking(string bookingId)
        {
            var booking = await _bookingService.CancelBookingAsync(bookingId);
            if (booking == null)
                return NotFound(new { Message = "Booking not found." });
            return Ok(booking);
        }
        
        [HttpGet("CancelledBookings")]
        public async Task<IActionResult> GetCancelledBookings()
        {
            var bookings = await _bookingService.GetCancelledBookingsAsync();
            return Ok(bookings);
        }
    }
}
