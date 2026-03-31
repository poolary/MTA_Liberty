using static System.Net.Mime.MediaTypeNames;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Mta_Project.UsersMta
{
        public class DtoLogin
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public bool Remember { get; set; }
            public string NewPassword { get; set; }

        }
        public class VerifyCode 
        {
        public string Email { get; set; }
        public string Code { get; set; }
        }

        public class NewPasswordDto
        {
            public string Email { get; set; }
            public string NewPassword { get; set; }
            public string ConfirmPassword { get; set; }
        }

        public class ResetPasswordDto
        {
            public string Email { get; set; }
            [JsonIgnore] public string Code { get; set; }


        }
    }
