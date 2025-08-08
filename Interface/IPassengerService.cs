// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using RailWayManager.Dtos;
// using RailWayManager.Models;

// namespace RailWayManager.Interface
// {
//     public interface IPassengerService
//     {
//         Task<List<Passenger>> GetAllPassengerAsync();
//         Task<Passenger> GetPassengerAsync(int id);
//         Task<Passenger> AddPassengerAsync(PassengerDto passenger);
//         Task<Passenger> UpdatePassengerAsync(int id, PassengerDto passenger);
//         Task<bool> DeletePassengerAsync(int id);
//     }
// }