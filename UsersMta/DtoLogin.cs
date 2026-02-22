using System.ComponentModel.DataAnnotations;

namespace MTA_BackEnd.UsersMta
{
    public class DtoLogin
    {
        public string Email { get; set; } 
        public string Password { get; set; }
        public bool Remember { get; set; }
        public string NewPassword { get; set; }

    }
}