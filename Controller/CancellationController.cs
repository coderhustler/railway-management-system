// File: Controllers/CancellationController.cs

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
    public class CancellationController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        public CancellationController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        
        [HttpPost("CancelBooking")]
        public async Task<IActionResult> CancelBooking([FromBody] CancellationDto cancellationDto)
        {
            if (string.IsNullOrEmpty(cancellationDto.PNR))
            {
                return BadRequest("PNR is required.");
            }
            
            var booking = await _bookingService.CancelBookingAsync(cancellationDto.PNR);
            if (booking == null)
            {
                return NotFound("Booking not found for the provided PNR.");
            }
            
            // Compute the updated available seats based on the booking's quota and seat type.
            int updatedAvailableSeats = 0;
            var train = booking.Train;
            var quotaType = booking.QuotaType.Trim().ToLower();
            var seatType = booking.SeatType.Trim().ToLower();
            
            if (quotaType == "general")
            {
                if (seatType == "ac")
                    updatedAvailableSeats = train.GeneralAcSeats;
                else if (seatType == "sleeper")
                    updatedAvailableSeats = train.GeneralSleeperSeats;
            }
            else if (quotaType == "tatkal")
            {
                if (seatType == "ac")
                    updatedAvailableSeats = train.TatkalAcSeats;
                else if (seatType == "sleeper")
                    updatedAvailableSeats = train.TatkalSleeperSeats;
            }
            
            return Ok(new
            {
                Message = $"Booking with PNR {booking.PNR} has been cancelled.",
                UpdatedAvailableSeats = updatedAvailableSeats,
                BookingStatus = booking.BookingStatus
            });
        }
    }
}
