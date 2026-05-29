using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TacticsGameServer.Models
{
    [Table("TeamBattles")]
    public class TeamBattle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string BattleCode { get; set; }

        // Команда 1 (до 3 игроков)
        public int? Player1Id { get; set; }
        public int? Player2Id { get; set; }
        public int? Player3Id { get; set; }

        // Команда 2 (до 3 игроков)
        public int? Player4Id { get; set; }
        public int? Player5Id { get; set; }
        public int? Player6Id { get; set; }

        public string Status { get; set; } = "waiting";

        // ВАЖНО: НЕ NULL поля
        public int CurrentTeamTurn { get; set; } = 1;
        public int CurrentPlayerIndex { get; set; } = 0;

        public string GameState { get; set; }

        public int? WinnerTeam { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}