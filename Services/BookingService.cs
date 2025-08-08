using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RailWayManager.Data;
using RailWayManager.Dtos;
using RailWayManager.Interface;
using RailWayManager.Models;

namespace RailWayManager.Services
{
    public class BookingService : IBookingService
    {
        private readonly RailwayDbContext _context;
        public BookingService(RailwayDbContext context)
        {
            _context = context;
        }
        
        public async Task<Booking> CreateBookingAsync(BookingDto bookingDto)
        {
            // Retrieve train details.
            var train = await _context.TrainTable.FindAsync(bookingDto.TrainId);
            if (train == null)
                throw new Exception("Train not found.");
            
            double farePerSeat = 0;
            bool seatsAvailable = false;
            string quotaType = bookingDto.QuotaType.Trim().ToLower();
            string seatType = bookingDto.SeatType.Trim().ToLower();

            if (quotaType == "general")
            {
                if (seatType == "ac")
                {
                    farePerSeat = train.GeneralAcFare;
                    seatsAvailable = train.GeneralAcSeats >= bookingDto.RequiredSeats;
                }
                else if (seatType == "sleeper")
                {
                    farePerSeat = train.GeneralSleeperFare;
                    seatsAvailable = train.GeneralSleeperSeats >= bookingDto.RequiredSeats;
                }
            }
            else if (quotaType == "tatkal")
            {
                if (seatType == "ac")
                {
                    farePerSeat = train.TatkalAcFare;
                    seatsAvailable = train.TatkalAcSeats >= bookingDto.RequiredSeats;
                }
                else if (seatType == "sleeper")
                {
                    farePerSeat = train.TatkalSleeperFare;
                    seatsAvailable = train.TatkalSleeperSeats >= bookingDto.RequiredSeats;
                }
            }
            
            if (!seatsAvailable)
                throw new Exception("Not enough seats available for the selected quota and seat type.");
            
            double totalFare = farePerSeat * bookingDto.RequiredSeats;
            
            var booking = new Booking
            {
                TrainId = bookingDto.TrainId,
                RequiredSeats = bookingDto.RequiredSeats,
                Source = bookingDto.Source,
                Destination = bookingDto.Destination,
                BookingDate = bookingDto.BookingDate,
                BookingStatus = "Active",
                TotalSeats = bookingDto.RequiredSeats,
                TotalFare = totalFare,
                QuotaType = bookingDto.QuotaType,
                SeatType = bookingDto.SeatType
            };
            
            _context.BookingTable.Add(booking);
            await _context.SaveChangesAsync();
            
            var payment = new Payment
            {
                BookingId = booking.BookingId,
                TotalAmount = totalFare,
                PaymentStatus = "pending"
            };
            _context.PaymentTable.Add(payment);
            await _context.SaveChangesAsync();
            
            booking.Payment = payment;
            return booking;
        }
        
        public async Task<Booking> EvaluateBookingAsync(int paymentId)
        {
            var payment = await _context.PaymentTable
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Train)
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Passengers)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
            
            if (payment == null || payment.PaymentStatus != "completed")
                throw new Exception("Payment not completed or payment record not found.");
            
            var booking = payment.Booking;
            var train = booking.Train;
            
            int passengerCount = await _context.PassengerTable.CountAsync(p => p.BookingId == booking.BookingId);
            if (passengerCount != booking.TotalSeats)
                throw new Exception("Incomplete passenger details. Please add all passengers before completing payment.");
            
            // Deduct seats from the train based on the quota and seat type.
            string quotaType = booking.QuotaType.Trim().ToLower();
            string seatType = booking.SeatType.Trim().ToLower();
            
            if (quotaType == "general")
            {
                if (seatType == "ac")
                {
                    if (train.GeneralAcSeats < booking.RequiredSeats)
                        throw new Exception("Insufficient General AC seats available.");
                    train.GeneralAcSeats -= booking.RequiredSeats;
                }
                else if (seatType == "sleeper")
                {
                    if (train.GeneralSleeperSeats < booking.RequiredSeats)
                        throw new Exception("Insufficient General Sleeper seats available.");
                    train.GeneralSleeperSeats -= booking.RequiredSeats;
                }
            }
            else if (quotaType == "tatkal")
            {
                if (seatType == "ac")
                {
                    if (train.TatkalAcSeats < booking.RequiredSeats)
                        throw new Exception("Insufficient Tatkal AC seats available.");
                    train.TatkalAcSeats -= booking.RequiredSeats;
                }
                else if (seatType == "sleeper")
                {
                    if (train.TatkalSleeperSeats < booking.RequiredSeats)
                        throw new Exception("Insufficient Tatkal Sleeper seats available.");
                    train.TatkalSleeperSeats -= booking.RequiredSeats;
                }
            }
            
            if (string.IsNullOrEmpty(booking.PNR))
                booking.PNR = "PNR" + booking.BookingId;
            
            await _context.SaveChangesAsync();
            return booking;
        }
        
        public async Task<Booking> GetBookingByPNRAsync(string pnr)
        {
            if (string.IsNullOrWhiteSpace(pnr))
                return null;
            
            var normalizedPNR = pnr.Trim().ToLowerInvariant();
            var booking = await _context.BookingTable
                .Include(b => b.Train)
                .Include(b => b.Passengers)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.PNR != null && b.PNR.ToLower() == normalizedPNR);
            
            return booking;
        }
        
        public async Task<Booking> CancelBookingAsync(string bookingId)
        {
            if (!int.TryParse(bookingId, out int id))
                return null;
            return await CancelBookingAsync(id);
        }
        
        public async Task<Booking> CancelBookingAsync(int bookingId)
        {
            var booking = await _context.BookingTable
                .Include(b => b.Train)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
            if (booking == null)
                return null;
            
            if (booking.BookingStatus == "Cancelled")
                return booking;
            
            booking.BookingStatus = "Cancelled";
            var train = booking.Train;
            string quotaType = booking.QuotaType.Trim().ToLower();
            string seatType = booking.SeatType.Trim().ToLower();
            
            if (quotaType == "general")
            {
                if (seatType == "ac")
                    train.GeneralAcSeats += booking.RequiredSeats;
                else if (seatType == "sleeper")
                    train.GeneralSleeperSeats += booking.RequiredSeats;
            }
            else if (quotaType == "tatkal")
            {
                if (seatType == "ac")
                    train.TatkalAcSeats += booking.RequiredSeats;
                else if (seatType == "sleeper")
                    train.TatkalSleeperSeats += booking.RequiredSeats;
            }
            
            await _context.SaveChangesAsync();
            return booking;
        }
        
        public async Task<List<Booking>> GetCancelledBookingsAsync()
        {
            return await _context.BookingTable
                .Where(b => b.BookingStatus == "Cancelled")
                .Include(b => b.Train)
                .ToListAsync();
        }
    }
}
