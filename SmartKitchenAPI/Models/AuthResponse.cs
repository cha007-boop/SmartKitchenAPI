namespace SmartKitchenAPI.Models
{
    /// <summary>Contains an issued authentication token.</summary>
    public class AuthResponse
    {
        /// <summary>The JWT bearer token.</summary>
        public string Token { get; set; } = string.Empty;
    }
}
