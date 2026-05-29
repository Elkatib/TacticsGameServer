using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TacticsGameServer.Models;

namespace TacticsGameServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("testdb")]
        public async Task<IActionResult> TestDatabase()
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                var usersCount = await _context.Users.CountAsync();

                return Ok(new
                {
                    connected = canConnect,
                    usersCount = usersCount,
                    message = "Подключение к БД работает!"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }
    }
}