using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailWayManager.Dtos;
using RailWayManager.Interface;
using RailWayManager.Models;

namespace RailWayManager.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainController : ControllerBase
    {
        private readonly ITrainService _trainService;
        
        public TrainController(ITrainService trainService)
        {
            _trainService = trainService;
        }
        
        [HttpGet("GetAllTrain")]
        public async Task<IActionResult> GetAllTrainAsync()
        {
            var trains = await _trainService.GetAllTrainAsync();
            if (trains == null || trains.Count == 0)
                return BadRequest("No Train Added");
            return Ok(trains);
        }
        
        [HttpGet("GetTrainById/{id}")]
        public async Task<IActionResult> GetTrainById(int id)
        {
            var train = await _trainService.GetTrainAsync(id);
            if (train == null)
                return BadRequest("Train not found");
            return Ok(train);
        }
        
        [HttpPost("AddTrain")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddTrainAsync([FromBody] TrainDto trainDto)
        {
            // Check for model validation errors.
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var train = await _trainService.AddTrainAsync(trainDto);
            if (train == null)
                return BadRequest("Train already present");
            return Ok(train);
        }
        
        [HttpPut("UpdateTrain/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTrain(int id, [FromBody] TrainDto trainDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var train = await _trainService.UpdateTrainAsync(id, trainDto);
            if (train == null)
                return BadRequest("Train not found");
            return Ok(train);
        }
        
        [HttpDelete("DeleteTrain/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTrain(int id)
        {
            var deleted = await _trainService.DeleteTrainAsync(id);
            if (!deleted)
                return BadRequest("Train Not Found");
            return Ok("Train Deleted Successfully");
        }
        
        [HttpPut("CancelTrain/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelTrain(int id)
        {
            var train = await _trainService.CancelTrainAsync(id);
            if (train == null)
                return BadRequest("Train not found");
            return Ok(new { Message = "Train cancelled successfully", Train = train });
        }
        
        [HttpGet("GetCancelledTrains")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCancelledTrains()
        {
            var cancelledTrains = await _trainService.GetCancelledTrainsAsync();
            if (cancelledTrains == null || cancelledTrains.Count == 0)
                return BadRequest("No cancelled trains found.");
            return Ok(cancelledTrains);
        }
    }
}
