using System.Collections.Generic;
using System.Threading.Tasks;
using RailWayManager.Dtos;
using RailWayManager.Models;

namespace RailWayManager.Interface
{
    public interface ITrainService
    {
        Task<List<Train>> GetAllTrainAsync();
        Task<Train> AddTrainAsync(TrainDto trainDto);
        Task<Train> UpdateTrainAsync(int id, TrainDto trainDto);
        Task<Train> GetTrainAsync(int id);
        Task<bool> DeleteTrainAsync(int id);

        Task<Train> CancelTrainAsync(int id);
        Task<List<Train>> GetCancelledTrainsAsync();
    }
}
