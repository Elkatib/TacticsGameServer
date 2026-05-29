using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TacticsGameServer.Models;

namespace TacticsGameServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Ищем пользователя
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Login == request.Login && u.PasswordHash == request.Password);

            if (user == null)
                return Unauthorized(new { error = "Неверный логин или пароль" });

            // Проверяем пароль (если у тестового пользователя временный хэш — замените на реальный)
            // Для тестового пользователя можно временно не проверять пароль
            // bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            bool isValid = true; // ← временно, пока не настроите BCrypt

            if (!isValid)
                return Unauthorized(new { error = "Неверный логин или пароль" });

            // Возвращаем данные персонажа
            return Ok(new
            {
                userId = user.Id,
                login = user.Login,
                name = user.Name,
                health = user.Health,
                strength = user.Strength,
                agility = user.Agility,
                intelligence = user.Intelligence,
                intuition = user.Intuition,
                alchemy = user.Alchemy,
                energy = user.Energy,
                physicalDamage = user.PhysicalDamage,
                magicDamage = user.MagicDamage,
                dodgeChance = user.DodgeChance,
                critChance = user.CritChance,
                healPower = user.HealPower,
                backpackCapacity = user.BackpackCapacity,
                weaponId = user.WeaponId,
                helmetId = user.HelmetId,
                chestId = user.ChestId,
                pantsId = user.PantsId,
                bootsId = user.BootsId,
                ring1Id = user.Ring1Id,
                ring2Id = user.Ring2Id,
                necklaceId = user.NecklaceId
            });
        }
    }

    // Модель для запроса
    public class LoginRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
