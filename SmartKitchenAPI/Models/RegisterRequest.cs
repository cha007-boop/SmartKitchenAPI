using System.ComponentModel.DataAnnotations;

namespace SmartKitchenAPI.Models
{
    public class RegisterRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8}$",
         ErrorMessage = "Password skal være mindst 8 tegn, indeholde mindst 1 småt bogstav mindst 1 stort bogstav, 1 specialtegn")]
        public string Password { get; set; } = string.Empty;
        
        //Uncomment to require valid email
        //[EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
