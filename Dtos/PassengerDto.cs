using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace RailWayManager.Dtos
{
    public class PassengerDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public string? Age { get; set; }
        [Required]
        public string? Address { get; set; }
        [Required]
        public string CreditNo { get; set; }
        [Required]
        public string BankName { get; set; }
    }
}