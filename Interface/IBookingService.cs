using System.Collections.Generic;
using System.Threading.Tasks;
using RailWayManager.Models;
using RailWayManager.Dtos;

namespace RailWayManager.Interface
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(BookingDto bookingDto);
        Task<Booking> EvaluateBookingAsync(int paymentId);
        Task<Booking> CancelBookingAsync(string bookingId);              
        Task<List<Booking>> GetCancelledBookingsAsync();                  
        Task<Booking> GetBookingByPNRAsync(string pnr);                    
    }
}
