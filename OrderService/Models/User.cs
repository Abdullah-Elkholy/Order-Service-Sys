using System.ComponentModel.DataAnnotations;

namespace OrderService.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Username { get; set; } = string.Empty;
        [Required]
        public string? PasswordHash { get; set; } = string.Empty;
        [Required]
        public UserRole? Role { get; set; } = UserRole.User;
        public enum UserRole
        {
            User,
            Admin
        }
    }
}
