// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.EntityFrameworkCore;
// using RailWayManager.Data;
// using RailWayManager.Dtos;
// using RailWayManager.Interface;
// using RailWayManager.Models;

// namespace RailWayManager.Services
// {
//     public class PassengerService : IPassengerService
//     {
//         private readonly RailwayDbContext _context;

//         public PassengerService(RailwayDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<List<Passenger>> GetAllPassengerAsync()
//         {
//             // return await _context.PassengerTable.ToListAsync();
//             var passengers = await _context.PassengerTable
//                                 // .Include(r => r.ticket)
//                                 .Include(r => r.Reservation)
//                                 .ThenInclude(r => r.Train)
//                                 .ToListAsync();
//             if (passengers == null || !passengers.Any())
//                 return new List<Passenger>();

//             return passengers.ToList();
//         }
//         public async Task<Passenger> GetPassengerAsync(int id)
//         {
//             // var val = await _context.PassengerTable.Where(v => v.PassengerId == id).FirstOrDefaultAsync();
//             // if (val == null)
//             //     return null;
//             // return val;

//             var passenger = await _context.PassengerTable
//                                 // .Include(r => r.ticket)
//                                 .Include(r => r.Reservation)
//                                 .ThenInclude(r=>r.TrainId)
//                                 .FirstOrDefaultAsync(v=>v.PassengerId==id);
//             if (passenger == null)
//                 return null;

//             return passenger;
            
//         }
//         public async Task<Passenger> AddPassengerAsync(PassengerDto passenger)
//         {
//             // var val = await _context.PassengerTable.FirstOrDefaultAsync(v => v.ReservationId == passenger.ReservationId);
//             // if (val != null)
//             //     return null;

//             var reservationDetails = await _context.ReservationTable.FirstOrDefaultAsync(v => v.ReservationId == passenger.ReservationId);

//             if (reservationDetails == null)
//                 return null;
                
//             var passDetails = new Passenger
//             {
//                 Name = passenger.Name,
//                 Address = passenger.Address,
//                 Gender = passenger.Gender,
//                 Age = passenger.Age,
//                 CreditNo = passenger.CreditNo,
//                 BankName = passenger.BankName,
//                 ReservationId=passenger.ReservationId
//             };

//             await _context.PassengerTable.AddAsync(passDetails);
//             await _context.SaveChangesAsync();

//             return passDetails;
//         }
//         public async Task<Passenger> UpdatePassengerAsync(int id, PassengerDto passenger)
//         {
//             var val = await _context.PassengerTable.FirstOrDefaultAsync(v => v.PassengerId == id);
//             if (val == null)
//                 return null;

//             // val.ReservationId = passenger.ReservationId;
//             val.Name = passenger.Name;
//             val.Address = passenger.Address;
//             val.Gender = passenger.Gender;
//             val.Age = passenger.Age;
//             val.CreditNo = passenger.CreditNo;
//             val.BankName = passenger.BankName;
//             val.ReservationId = passenger.ReservationId;

//             var reservationDetails = await _context.ReservationTable.FirstOrDefaultAsync(v => v.ReservationId == passenger.ReservationId);
//             if (reservationDetails == null)
//             {
//                 // val.Reservation = reservationDetails;
//                 return null;
//             }

//             await _context.SaveChangesAsync();
//             return val;
//         }
//         public async Task<bool> DeletePassengerAsync(int id)
//         {
//             var val = await _context.PassengerTable.FirstOrDefaultAsync(v => v.PassengerId == id);
//             if (val == null)
//                 return false;

//             _context.PassengerTable.Remove(val);
//             await _context.SaveChangesAsync();
//             return true;
//         }
//     }
// }