using RailWayManager.Models;

namespace RailWayManager.Dtos
{
    public class PaymentCompleteResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        // If successful, return the confirmed booking with PNR.
        public Booking booking { get; set; }
    }
}
