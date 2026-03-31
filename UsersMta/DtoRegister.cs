using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Mta_Project.UsersMta
{       
    public class DtoRegister
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        [JsonIgnore] public string Role { get; set; } = "user";
    }
}