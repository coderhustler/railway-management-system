using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Dtos
{
    public class PaymentDto
    {
        [Required]
        public int PaymentId { get; set; }
        
        [Required]
        public double AmountPaid { get; set; }
        
        [Required(ErrorMessage = "Card Number is required.")]
        public string CardNo { get; set; }
        
        [Required(ErrorMessage = "Bank Number is required.")]
        public string BankNo { get; set; }
    }
}
