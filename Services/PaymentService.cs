using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RailWayManager.Data;
using RailWayManager.Interface;
using RailWayManager.Models;
using RailWayManager.Dtos;

namespace RailWayManager.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly RailwayDbContext _context;
        private readonly IBookingService _bookingService;
        
        public PaymentService(RailwayDbContext context, IBookingService bookingService)
        {
            _context = context;
            _bookingService = bookingService;
        }
        
        public async Task<Payment> GetPaymentByIdAsync(int paymentId)
        {
            return await _context.PaymentTable
                .Include(p => p.Booking)
                .ThenInclude(b => b.Train)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
        }
        
        public async Task<List<Payment>> GetAllPaymentsAsync()
        {
            return await _context.PaymentTable
                .Include(p => p.Booking)
                .ThenInclude(b => b.Train)
                .ToListAsync();
        }
        
        public async Task<PaymentCompleteResponse> CompletePaymentAsync(PaymentDto paymentDto)
        {
            var response = new PaymentCompleteResponse();
            
            // At this point, our DTO validation ensures CardNo and BankNo are provided.
            var payment = await _context.PaymentTable
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Passengers)
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Train)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentDto.PaymentId);
                
            if (payment == null)
            {
                response.IsSuccess = false;
                response.Message = "Payment record not found.";
                return response;
            }
            
            var booking = payment.Booking;
            int passengerCount = await _context.PassengerTable.CountAsync(p => p.BookingId == booking.BookingId);
            
            if (passengerCount != booking.TotalSeats)
            {
                response.IsSuccess = false;
                response.Message = "Please add all passengers before completing payment.";
                return response;
            }
            
            if (paymentDto.AmountPaid != payment.TotalAmount)
            {
                response.IsSuccess = false;
                response.Message = "Full payment not completed. Paid amount does not match total fare.";
                return response;
            }
            
            // Validations passed; update the payment record.
            payment.AmountPaid = paymentDto.AmountPaid;
            payment.PaymentStatus = "completed";
            payment.CardNo = paymentDto.CardNo;
            payment.BankNo = paymentDto.BankNo;
            await _context.SaveChangesAsync();
            
            // Finalize the booking.
            var finalBooking = await _bookingService.EvaluateBookingAsync(payment.PaymentId);
            response.IsSuccess = true;
            response.Message = "Payment completed and booking confirmed.";
            response.booking = finalBooking;
            return response;
        }
    }
}
