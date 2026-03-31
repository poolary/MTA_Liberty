using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Mta_Project.UsersMta
{
    public class UsersEntity
    {
        public UsersEntity() { }

        public UsersEntity(int uid, string name, string email, string password)
        {
            Id = uid;
            Name = name;
            Email = email;
            Password = password;
            Role = "user";
            CreatedAt = DateTime.Now;
        }
        public string Name { get; set; }
        private string email;
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Password { get; set; }
        [JsonIgnore][Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
        [JsonIgnore] public string Role { get; set; } = "user";
        [JsonIgnore] public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        [JsonIgnore] public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        [JsonIgnore] public bool TwoFactorEnabled { get; set; }
        [JsonIgnore] public string? ResetCode { get; set; }
        [JsonIgnore] public DateTime? ResetCodeExpiration { get; set; }
        [JsonIgnore] public string? ResetToken { get; set; }
        [JsonIgnore] public DateTime? TokenExpires { get; set; }
    }

    public class JwtSettings
    {
        public string PrivateKey { get; set; }
    }
    public class EmailSettings
    {
        public string EmailGm { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}