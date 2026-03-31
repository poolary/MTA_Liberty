using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using Mta_Project.Database;
using Mta_Project.Services;
using Mta_Project.UsersMta;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace Mta_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MtaController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly ServicesToApiHttp _services;
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;
        //private readonly UserManager<MtaController> _userManager;
        private readonly EmailSettings _settings;

        public MtaController(JwtService jwtService, AppDbContext appDbContext, ServicesToApiHttp services, IUserRepository userRepository, EmailSettings settings)
        {
            _appDbContext = appDbContext;
            _services = services;
            _userRepository = userRepository;
            _jwtService = jwtService;
            _settings = settings;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] DtoRegister dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                if (string.IsNullOrEmpty(dto.Password) || dto.Password.Length < 8)
                {
                    return BadRequest(new { message = "Password must be at least 8 characters long." });
                }
                if (string.IsNullOrEmpty(dto.Name))
                {
                    return BadRequest(new { message = "Name is required." });
                }
                if (string.IsNullOrWhiteSpace(dto.Email) || !MailAddress.TryCreate(dto.Email, out _))
                {
                    return BadRequest(new { message = "Invalid email format" });
                }
                if (await _appDbContext._UsersMTA.AnyAsync(u => u.Email == dto.Email))
                {
                    return BadRequest(new { message = "Email already in use" });
                }

                var user = new UsersEntity
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = dto.Role
                };

                _appDbContext._UsersMTA.Add(user);
                await _appDbContext.SaveChangesAsync();
                /*var response = new
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                };
                return Ok(response);*/
                return Ok(new { message = "Register successful" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] DtoLogin dto)
        {

            var user = await _appDbContext._UsersMTA.FirstOrDefaultAsync(u => u.Email == dto.Email);
            bool valid = user != null && BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            try
            {
                if (string.IsNullOrEmpty(dto.Email) && string.IsNullOrEmpty(dto.Password))
                {
                    return BadRequest(new { message = "Please fill in the required fields" });
                }
                if (string.IsNullOrEmpty(dto.Email) || user == null || !valid || string.IsNullOrEmpty(dto.Password))
                {
                    return BadRequest(new { message = "Incorrect email or password." });
                }
            }

            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }

            var jwt = _jwtService.generate(user.Id);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            if (dto.Remember)
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(3);
            }
            else
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddHours(1);
            }

            Response.Cookies.Append("jwt", jwt, cookieOptions);

            await _appDbContext.SaveChangesAsync();

            return Ok(new{message= "Login succeessful", token = jwt});
        }

       /* [HttpGet("User")]
        public IActionResult User()
        {
            try
            {
                var jwt = Request.Cookies["jwt"];

                var token = _jwtService.Verify(jwt);

                int userId = int.Parse(token.Issuer);

                var user = _userRepository.GetById(userId);

                return Ok(user);
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message);
            }

        }*/
        [HttpDelete("Logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            });

            return Ok("Logout successful");
        }

        [HttpPost("SendEmail")]
        public async Task<IActionResult> SendEmail(ResetPasswordDto dto)
        {
            var EmailGm = _settings.EmailGm;
            var Email = _settings.Email;
            var Password = _settings.Password;

            var user = await _appDbContext._UsersMTA.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
            {
                return BadRequest(new { message = "That email doesn't exist in the db." });
            }
            var smtp = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(EmailGm, Password
             )
            };

            var bytes = new byte[6];
            RandomNumberGenerator.Fill(bytes);
            dto.Code = (BitConverter.ToUInt32(bytes, 0) % 900000 + 100000).ToString();

            var mail = new MailMessage()
            {
                From = new MailAddress(Email,
                "EduardoDevzin"),
                Subject = "Verification Code",
                IsBodyHtml = true,
                Body = $"<i>Your code is: {dto.Code}.</i>. \n This code will expire in 3 min."
            };

            mail.To.Add(dto.Email);
            user.ResetCode = dto.Code;
            user.ResetCodeExpiration = DateTime.UtcNow.AddMinutes(3);
            await _appDbContext.SaveChangesAsync();
            smtp.Send(mail);
            return Ok("Code sent successfully.");
        }

        [HttpPost("AutoLogin")]
        public async Task<IActionResult> AutoLogin() 
        {
            var jwt = Request.Headers["Authorization"]
            .ToString()
            .Replace("Bearer ", "");

            try
            {
                var principal = _jwtService.Verify(jwt);

                var userÍd = principal.Claims.First(c => c.Type == "Id").Value;

                return Ok(new { message = "Auto-login successful.", userId = userÍd });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("VerifyCode")]
        public async Task<IActionResult> Verify_Code([FromBody] VerifyCode verify) 
        {
            var user = await _appDbContext._UsersMTA.FirstOrDefaultAsync(u => u.Email == verify.Email);
            if (user == null) { 
                return BadRequest(new { message = "That email doesn't exist in the db." });
            }
            if (user.ResetCode != verify.Code)
            {
                return BadRequest(new { message = "invalid code." });
            }
            if (DateTime.UtcNow > user.ResetCodeExpiration)
            {
                return BadRequest(new { message = "Code Expired." });
            }

            var jwt = _jwtService.generate(user.Id);
            return Ok(new { message = "Redirecting you to the page to change your password.", token = jwt });
        }



        [HttpPatch("UpdateSenha")]
        public async Task<IActionResult> UpdateSenha([FromBody] NewPasswordDto dto)
        {
            var jwt = Request.Headers["Authorization"]
            .ToString()
            .Replace("Bearer ", "");

            var principal = _jwtService.Verify(jwt);
            var userId = principal.Claims.First(c => c.Type == "Id").Value;

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest("Senha inválida.");
            if (dto.NewPassword != dto.ConfirmPassword)
                return BadRequest("Passwords do not match.");

            var user = await _appDbContext._UsersMTA
                .FirstOrDefaultAsync(u => u.Id == int.Parse(userId));

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await _appDbContext.SaveChangesAsync();

            return Ok(new{ mesasage ="Updated"});
        }
    }
}