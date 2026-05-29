using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TacticsGameServer.Models;

namespace TacticsGameServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BattleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BattleController(AppDbContext context)
        {
            _context = context;
        }

        // ==================== СОЗДАНИЕ КОМНАТЫ ====================
        [HttpPost("create")]
        public async Task<IActionResult> CreateBattle([FromBody] CreateBattleRequest request)
        {
            try
            {
                // Проверяем, существует ли игрок
                var player = await _context.Users.FindAsync(request.PlayerId);
                if (player == null)
                    return NotFound(new { error = "Игрок не найден" });

                // Генерируем уникальный код битвы
                string battleCode;
                do
                {
                    battleCode = GenerateBattleCode();
                } while (await _context.TeamBattles.AnyAsync(b => b.BattleCode == battleCode));

                // Создаём битву
                var battle = new TeamBattle
                {
                    BattleCode = battleCode,
                    Player1Id = request.PlayerId,
                    Status = "waiting",
                    CurrentTeamTurn = 1,
                    CurrentPlayerIndex = 0,
                    GameState = "{}"
                };

                _context.TeamBattles.Add(battle);
                await _context.SaveChangesAsync();

                return Ok(new { battleId = battle.Id, battleCode });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при создании комнаты", details = ex.Message });
            }
        }

        // ==================== ПРИСОЕДИНЕНИЕ К КОМНАТЕ ====================
        [HttpPost("join")]
        public async Task<IActionResult> JoinBattle([FromBody] JoinBattleRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.BattleCode))
                    return BadRequest(new { error = "Не указан код битвы" });

                // Находим битву
                var battle = await _context.TeamBattles
                    .FirstOrDefaultAsync(b => b.BattleCode == request.BattleCode && b.Status == "waiting");

                if (battle == null)
                    return NotFound(new { error = "Комната не найдена или игра уже началась" });

                // Проверяем, не в этой ли уже комнате игрок
                if (battle.Player1Id == request.PlayerId || battle.Player2Id == request.PlayerId ||
                    battle.Player3Id == request.PlayerId || battle.Player4Id == request.PlayerId ||
                    battle.Player5Id == request.PlayerId || battle.Player6Id == request.PlayerId)
                {
                    return BadRequest(new { error = "Вы уже в этой комнате" });
                }

                // Определяем, в какую команду идти
                int targetTeam = (request.Team == 1 || request.Team == 2) ? request.Team : 2;

                // Пытаемся добавить игрока в команду
                bool added = false;

                if (targetTeam == 1)
                {
                    if (battle.Player1Id == null) { battle.Player1Id = request.PlayerId; added = true; }
                    else if (battle.Player2Id == null) { battle.Player2Id = request.PlayerId; added = true; }
                    else if (battle.Player3Id == null) { battle.Player3Id = request.PlayerId; added = true; }
                    else return BadRequest(new { error = "Команда 1 уже заполнена (максимум 3 игрока)" });
                }
                else // team 2
                {
                    if (battle.Player4Id == null) { battle.Player4Id = request.PlayerId; added = true; }
                    else if (battle.Player5Id == null) { battle.Player5Id = request.PlayerId; added = true; }
                    else if (battle.Player6Id == null) { battle.Player6Id = request.PlayerId; added = true; }
                    else return BadRequest(new { error = "Команда 2 уже заполнена (максимум 3 игрока)" });
                }

                if (!added)
                    return BadRequest(new { error = "Не удалось добавить игрока в команду" });

                await _context.SaveChangesAsync();

                // Проверяем, можно ли начать игру
                bool canStart = (battle.Player1Id != null || battle.Player2Id != null || battle.Player3Id != null) &&
                                (battle.Player4Id != null || battle.Player5Id != null || battle.Player6Id != null);

                return Ok(new { battleId = battle.Id, canStart, message = $"Вы присоединились к команде {targetTeam}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при присоединении к комнате", details = ex.Message });
            }
        }

        // ==================== НАЧАЛО ИГРЫ ====================
        [HttpPost("start/{battleId}")]
        public async Task<IActionResult> StartBattle(int battleId, [FromBody] StartBattleRequest request)
        {
            try
            {
                var battle = await _context.TeamBattles.FindAsync(battleId);
                if (battle == null)
                    return NotFound(new { error = "Битва не найдена" });

                if (battle.Status != "waiting")
                    return BadRequest(new { error = "Битва уже началась или завершена" });

                // Проверяем, что создатель битвы начинает
                bool isTeam1Player = battle.Player1Id == request.PlayerId ||
                                     battle.Player2Id == request.PlayerId ||
                                     battle.Player3Id == request.PlayerId;

                if (!isTeam1Player)
                    return Unauthorized(new { error = "Только игрок команды 1 может начать битву" });

                // Проверяем, что в каждой команде есть хотя бы 1 игрок
                bool team1HasPlayers = battle.Player1Id != null || battle.Player2Id != null || battle.Player3Id != null;
                bool team2HasPlayers = battle.Player4Id != null || battle.Player5Id != null || battle.Player6Id != null;

                if (!team1HasPlayers || !team2HasPlayers)
                    return BadRequest(new { error = "В каждой команде должен быть хотя бы 1 игрок" });

                battle.Status = "active";
                battle.CurrentTeamTurn = 1;
                battle.CurrentPlayerIndex = 0;
                battle.GameState = InitializeGameState(battle);

                await _context.SaveChangesAsync();

                return Ok(new { message = "Битва началась!", gameState = battle.GameState });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при начале битвы", details = ex.Message });
            }
        }

        // ==================== ПОЛУЧЕНИЕ СТАТУСА БИТВЫ ====================
        [HttpGet("status/{battleId}")]
        public async Task<IActionResult> GetBattleStatus(int battleId)
        {
            try
            {
                var battle = await _context.TeamBattles.FindAsync(battleId);
                if (battle == null)
                    return NotFound(new { error = "Битва не найдена" });

                // Определяем, кто сейчас ходит
                int? currentPlayerId = null;
                if (battle.Status == "active")
                {
                    currentPlayerId = GetCurrentPlayerId(battle);
                }

                return Ok(new
                {
                    battle.Status,
                    battle.CurrentTeamTurn,
                    currentPlayerId,
                    battle.GameState,
                    battle.WinnerTeam,
                    team1Players = new int?[] { battle.Player1Id, battle.Player2Id, battle.Player3Id }.Where(p => p != null).ToList(),
                    team2Players = new int?[] { battle.Player4Id, battle.Player5Id, battle.Player6Id }.Where(p => p != null).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при получении статуса", details = ex.Message });
            }
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        private string GenerateBattleCode()
        {
            var chars = "ABCDEFGHJKLMNPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private string InitializeGameState(TeamBattle battle)
        {
            // Собираем всех игроков команды 1
            var team1Players = new List<int?>();
            if (battle.Player1Id != null) team1Players.Add(battle.Player1Id);
            if (battle.Player2Id != null) team1Players.Add(battle.Player2Id);
            if (battle.Player3Id != null) team1Players.Add(battle.Player3Id);

            // Собираем всех игроков команды 2
            var team2Players = new List<int?>();
            if (battle.Player4Id != null) team2Players.Add(battle.Player4Id);
            if (battle.Player5Id != null) team2Players.Add(battle.Player5Id);
            if (battle.Player6Id != null) team2Players.Add(battle.Player6Id);

            var units = new List<object>();

            // Команда 1 — левая сторона (x = 0, 1, 2)
            for (int i = 0; i < team1Players.Count; i++)
            {
                units.Add(new
                {
                    playerId = team1Players[i],
                    team = 1,
                    x = i,
                    y = 2,
                    unitType = "Warrior",
                    hp = 300,
                    maxHp = 300
                });
            }

            // Команда 2 — правая сторона (x = 5, 6, 7)
            for (int i = 0; i < team2Players.Count; i++)
            {
                units.Add(new
                {
                    playerId = team2Players[i],
                    team = 2,
                    x = 7 - i,
                    y = 3,
                    unitType = "Warrior",
                    hp = 300,
                    maxHp = 300
                });
            }

            var gameState = new { width = 8, height = 6, units };
            return System.Text.Json.JsonSerializer.Serialize(gameState);
        }

        private int? GetCurrentPlayerId(TeamBattle battle)
        {
            // Защита от NULL
            if (battle.Status != "active")
                return null;

            // Получаем живых игроков команды 1
            var team1Players = new List<int?>();
            if (battle.Player1Id != null) team1Players.Add(battle.Player1Id);
            if (battle.Player2Id != null) team1Players.Add(battle.Player2Id);
            if (battle.Player3Id != null) team1Players.Add(battle.Player3Id);

            // Получаем живых игроков команды 2
            var team2Players = new List<int?>();
            if (battle.Player4Id != null) team2Players.Add(battle.Player4Id);
            if (battle.Player5Id != null) team2Players.Add(battle.Player5Id);
            if (battle.Player6Id != null) team2Players.Add(battle.Player6Id);

            // Защита от некорректных индексов
            int currentTeamTurn = battle.CurrentTeamTurn;
            int currentPlayerIndex = battle.CurrentPlayerIndex;

            if (currentTeamTurn == 1)
            {
                if (currentPlayerIndex < team1Players.Count)
                    return team1Players[currentPlayerIndex];
                else
                    return null;
            }
            else if (currentTeamTurn == 2)
            {
                if (currentPlayerIndex < team2Players.Count)
                    return team2Players[currentPlayerIndex];
                else
                    return null;
            }

            return null;
        }
    }

    // ==================== МОДЕЛИ ЗАПРОСОВ ====================

    public class CreateBattleRequest
    {
        public int PlayerId { get; set; }
    }

    public class JoinBattleRequest
    {
        public string BattleCode { get; set; }
        public int PlayerId { get; set; }
        public int Team { get; set; } = 2;
    }

    public class StartBattleRequest
    {
        public int PlayerId { get; set; }
    }
}