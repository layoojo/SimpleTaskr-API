using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SimpleTaskr.Models
{
    public class UserItem
    {
        public int Id { get; set; }
      
        public string? Name { get; set; }

        [Required]
        [MaxLength(64)]
        public string Username { get; set; } = string.Empty;

        [JsonIgnore]
        public string? NormalizedUsername { get; private set; }

        [JsonIgnore]
        public string? PasswordHash { get; set; } = String.Empty; //Hiding the password hash from the API response

        public string Role { get; set; } = UserRoles.User;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
