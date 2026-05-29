using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TacticsGameServer.Models
{
    [Table("BattlePlayers")]
    public class BattlePlayer
    {
        [Key]
        public int Id { get; set; }

        public int BattleId { get; set; }
        public int PlayerId { get; set; }
        public int Team { get; set; }          // 1 или 2
        public string UnitType { get; set; }   // рыцарь, лучник, маг
        public int PosX { get; set; } = 0;
        public int PosY { get; set; } = 0;
        public int CurrentHp { get; set; }
        public bool IsAlive { get; set; } = true;
        public bool HasActedThisRound { get; set; } = false;

        [ForeignKey(nameof(BattleId))]
        public virtual TeamBattle Battle { get; set; }

        [ForeignKey(nameof(PlayerId))]
        public virtual User Player { get; set; }
    }
}