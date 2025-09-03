
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;
using Todo.Application.Todos.Queries;
using Todo.Domain.Entities;
using BCrypt.Net;

namespace Todo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    /// <summary>
    /// Аутентификация: регистрация и вход.
    /// </summary>
    public class AuthController : ControllerBase
    {
        private readonly IApplicationDbContext _db;
        private readonly Todo.Application.Common.Interfaces.IJwtTokenService _jwt;

        /// <summary>
        /// Инициализация контроллера аутентификации.
        /// </summary>
        public AuthController(IApplicationDbContext db, Todo.Application.Common.Interfaces.IJwtTokenService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        /// <summary>Данные для регистрации.</summary>
        public record RegisterRequest(string Username, string Password);
        /// <summary>Данные для входа.</summary>
        public record LoginRequest(string Username, string Password);

        /// <summary>
        /// Регистрация нового пользователя.
        /// </summary>
        /// <param name="req">Имя пользователя и пароль.</param>
        /// <returns>Идентификатор и имя созданного пользователя.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Username and password are required.");

            var exists = await _db.Users.AnyAsync(x => x.Username == req.Username);
            if (exists) return BadRequest("User already exists.");

            var user = new User
            {
                Username = req.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync(CancellationToken.None);

            return Ok(new { user.Id, user.Username });
        }

        /// <summary>
        /// Аутентификация пользователя и выдача JWT токена.
        /// </summary>
        /// <param name="req">Имя пользователя и пароль.</param>
        /// <returns>JWT токен при успешной авторизации.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _db.Users.SingleOrDefaultAsync(x => x.Username == req.Username);
            if (user == null) return Unauthorized("Invalid credentials.");

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            var token = _jwt.CreateToken(user.Id, user.Username);
            return Ok(new { token });
        }
    }
}
