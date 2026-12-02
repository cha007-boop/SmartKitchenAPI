using System.ComponentModel.DataAnnotations;

namespace SmartKitchenAPI.Models
{
    public class RegisterRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*[^a-zA-Z0-9]).{8,100}$",
         ErrorMessage = "Password skal være mindst 8 tegn, max 100 tegn, indeholde mindst 1 småt bogstav mindst 1 stort bogstav, 1 specialtegn")]
        public string Password { get; set; } = string.Empty;
        
        //Uncomment to require valid email
        //[EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
