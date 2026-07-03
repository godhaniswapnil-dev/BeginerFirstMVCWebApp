using System.ComponentModel.DataAnnotations;

namespace FirstMVCWebApp.Models
{
    public class User
    {
        [Key]
        public int id { get; set; }

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
        public string? Username { get; internal set; }
    }
}
