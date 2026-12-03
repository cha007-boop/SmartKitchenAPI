using System.ComponentModel.DataAnnotations;

namespace SmartKitchenAPI.Models
{
    /// <summary>Contains registration details submitted by a client.</summary>
    public class RegisterRequest
    {
        /// <summary>The requested username.</summary>
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Username { get; set; } = string.Empty;

        /// <summary>The requested password.</summary>
        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*[^a-zA-Z0-9]).{8,100}$",
         ErrorMessage = "Password skal være mindst 8 tegn, max 100 tegn, indeholde mindst 1 småt bogstav mindst 1 stort bogstav, 1 specialtegn")]
        public string Password { get; set; } = string.Empty;
        
        /// <summary>The optional email address.</summary>
        //[EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
