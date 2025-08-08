// File: Dtos/CancellationDto.cs
using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Dtos
{
    public class CancellationDto
    {
        [Required]
        public string PNR { get; set; }
    }
}
