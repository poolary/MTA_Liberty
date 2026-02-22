using System.Text.Json.Serialization;

namespace MTA_BackEnd.UsersMta
{
        public class ResetPasswordDto
        {
            public string Email { get; set; }
           [JsonIgnore] public string Code { get; set; }
            
        
    }
}
