using System.Text.Json.Serialization;

namespace MTA_BackEnd.UsersMta
{
    public class NewPasswordDto
    {
        public string Email { get; set; }
         public string NewPassword { get; set; }
    }
}
