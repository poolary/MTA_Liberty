using MailKit.Net.Smtp;
using System.Security.Cryptography;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using MTA_BackEnd.Database;
using MTA_BackEnd.Services;
using MTA_BackEnd.UsersMta;
using System.Runtime;
using System.Net.Mail;
using System.Net;
using System.Text.Json.Serialization;

namespace MTA_BackEnd.Controllers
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
        //private readonly EmailSettings _settings;

        public MtaController(JwtService jwtService, AppDbContext appDbContext, ServicesToApiHttp services, IUserRepository userRepository)
        {
            _appDbContext = appDbContext;
            _services = services;
            _userRepository = userRepository;
            _jwtService = jwtService;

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
                    return BadRequest("Password must be at least 8 characters long.");
                }
                if (string.IsNullOrEmpty(dto.Name))
                {
                    return BadRequest("Name is required.");
                }
                if (string.IsNullOrWhiteSpace(dto.Email) || !MailAddress.TryCreate(dto.Email, out _))
                {
                    return BadRequest("Invalid email format");
                }
                if (await _appDbContext._UsersMTA.AnyAsync(u => u.Email == dto.Email))
                {
                    return BadRequest("Email already in use");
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
                return Ok(new { message = "Cadastro realizado com sucesso" });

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
                    return BadRequest("Preencha os campos exigidos.");
                }
                if (string.IsNullOrEmpty(dto.Email) || user == null)
                {
                    return BadRequest("O email não foi encontrado.");
                }
                if (!valid || string.IsNullOrEmpty(dto.Password))
                {
                    return Unauthorized("Senha incorreta.");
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
                Secure = false,
                SameSite = SameSiteMode.Strict
            };

            if (dto.Remember)
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(3);
            }

            Response.Cookies.Append("jwt", jwt, cookieOptions);

            await _appDbContext.SaveChangesAsync();

            return Ok("Login realizado com sucesso");
        }

        [HttpGet("User")]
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

        }
     [HttpDelete("Logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt", new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict
            });

            return Ok("Logout realizado");
        }

        [HttpPost("SendEmail")]
        public async Task<IActionResult> SendEmail(ResetPasswordDto dto)
        {
            var user = new UsersEntity();
            
            var smtp = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("eduardoribeirovieira2007@gmail.com",
             @"ahrp fcpe uokt uwtt"
             )
            };

            //smtp.Send("eduardoribeirovieira2007@gmail.com", "poolarp.2007@gmail.com", "subject", "body");

            var bytes = new byte[6];
            RandomNumberGenerator.Fill(bytes);
            dto.Code = (BitConverter.ToUInt32(bytes, 0) % 900000 + 100000).ToString();

            var mail = new MailMessage()
            {
                From = new MailAddress("eduardoribeirovieira2007@k23-software.net",
                "Eduardo"),
                Subject = "Código de verificação",
                IsBodyHtml = true,
                Body = $"<i>Seu código é: {dto.Code}.</i>"
            };
            mail.To.Add(dto.Email);
            user.ResetCode = dto.Code;
            user.ResetCodeExpiration = DateTime.UtcNow.AddMinutes(3);
            await _appDbContext.SaveChangesAsync();

            if (DateTime.UtcNow > user.ResetCodeExpiration)
            { 
                user.ResetCode = null;
                user.ResetCodeExpiration = DateTime.MinValue;
                await _appDbContext.SaveChangesAsync();
                return BadRequest("Código expirado");
            }
            if (user.ResetCode != dto.Code)
            {
                return BadRequest("Código inválido.");
            }
            
            //mail.CC.Add("Recipient");
            //mail.Bcc.Add("Recipient");
            //mail.Attachments.Add(new Attachment(@"C:\Users\lorie\OneDrive\Documentos\Um drive\OneDrive\Imagens\GitHub.jpeg"));
            
            smtp.Send(mail);
            return Ok("Código enviado com sucesso.");
        }


        [HttpPatch("UpdateSenha")]
        public async Task<IActionResult> UpdateSenha([FromBody] NewPasswordDto dto)
        {
            var user = await _appDbContext._UsersMTA.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return BadRequest("Algo deu errado.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await _appDbContext.SaveChangesAsync();

            return Ok("Senha alterada com sucesso.");
        }

    }
    }
