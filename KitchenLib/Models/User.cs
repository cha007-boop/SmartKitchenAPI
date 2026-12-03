using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace KitchenLib.Models
{
    /// <summary>Represents an application user.</summary>
    [ExcludeFromCodeCoverage]
    public class User
    {
        /// <summary>The user identifier.</summary>
        public int Id { get; set; }
        /// <summary>The username.</summary>
        public string Username { get; set; } = string.Empty;
        /// <summary>The email address.</summary>
        public string Email { get; set; } = string.Empty;
        /// <summary>The hashed password.</summary>
        public string PasswordHash { get; set; } = string.Empty;
    }
}
