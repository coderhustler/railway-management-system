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
    public class TrainServices : ITrainService
    {
        private readonly RailwayDbContext _context;
        public TrainServices(RailwayDbContext context)
        {
            _context = context;
        }

        public async Task<List<Train>> GetAllTrainAsync()
        {
            return await _context.TrainTable.ToListAsync();
        }

        public async Task<Train> GetTrainAsync(int id)
        {
            return await _context.TrainTable.FirstOrDefaultAsync(t => t.TrainId == id);
        }

        public async Task<Train> AddTrainAsync(TrainDto trainDto)
        {
            // Check for existing train based on TrainName.
            var existingTrain = await _context.TrainTable
                                          .FirstOrDefaultAsync(t => t.TrainName == trainDto.TrainName);
            if (existingTrain != null)
                return null;

            // Create new Train using quota and seat details.
            var train = new Train
            {
                TrainName = trainDto.TrainName,
                Source = trainDto.Source,
                Destination = trainDto.Destination,
                DepartureDate = trainDto.DepartureDate,
                ArrivalDate = trainDto.ArrivalDate,

                // Removed assignment for TicketFare and AvailableSeats.
                // Set new quota-specific fields:
                GeneralAcSeats = trainDto.GeneralAcSeats,
                GeneralSleeperSeats = trainDto.GeneralSleeperSeats,
                GeneralAcFare = trainDto.GeneralAcFare,
                GeneralSleeperFare = trainDto.GeneralSleeperFare,
                TatkalAcSeats = trainDto.TatkalAcSeats,
                TatkalSleeperSeats = trainDto.TatkalSleeperSeats,
                TatkalAcFare = trainDto.TatkalAcFare,
                TatkalSleeperFare = trainDto.TatkalSleeperFare
            };

            _context.TrainTable.Add(train);
            await _context.SaveChangesAsync();
            return train;
        }

        public async Task<Train> UpdateTrainAsync(int id, TrainDto trainDto)
        {
            var train = await _context.TrainTable.FirstOrDefaultAsync(t => t.TrainId == id);
            if (train == null)
                return null;
            
            train.TrainName = trainDto.TrainName;
            train.Source = trainDto.Source;
            train.Destination = trainDto.Destination;
            train.DepartureDate = trainDto.DepartureDate;
            train.ArrivalDate = trainDto.ArrivalDate;
            
            // Update quota details.
            train.GeneralAcSeats = trainDto.GeneralAcSeats;
            train.GeneralSleeperSeats = trainDto.GeneralSleeperSeats;
            train.GeneralAcFare = trainDto.GeneralAcFare;
            train.GeneralSleeperFare = trainDto.GeneralSleeperFare;
            train.TatkalAcSeats = trainDto.TatkalAcSeats;
            train.TatkalSleeperSeats = trainDto.TatkalSleeperSeats;
            train.TatkalAcFare = trainDto.TatkalAcFare;
            train.TatkalSleeperFare = trainDto.TatkalSleeperFare;

            await _context.SaveChangesAsync();
            return train;
        }

        public async Task<bool> DeleteTrainAsync(int id)
        {
            var train = await _context.TrainTable.FirstOrDefaultAsync(t => t.TrainId == id);
            if (train == null)
                return false;

            _context.TrainTable.Remove(train);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Train> CancelTrainAsync(int id)
        {
            var train = await _context.TrainTable.FirstOrDefaultAsync(t => t.TrainId == id);
            if (train == null)
                return null;
            train.IsCancelled = true;
            await _context.SaveChangesAsync();
            return train;
        }

        public async Task<List<Train>> GetCancelledTrainsAsync()
        {
            return await _context.TrainTable.Where(t => t.IsCancelled).ToListAsync();
        }
    }
}
