using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Dtos
{
    public class SignUp
    {
        [Required]
        public string Name { get; set; }
        
        [Required, EmailAddress]
        public string Email { get; set; }
        
        [Required, MinLength(6)]
        public string Password { get; set; }
        
        // Role input: Expected values are "Admin" or "User" (case insensitive)
        [Required]
        public string Role { get; set; }
    }
}
