using System.ComponentModel.DataAnnotations;

namespace TacticsGameServer.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Login { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        // === Данные персонажа ===
        public string Name { get; set; } = "ГореЛучник";

        // Основные характеристики
        public int Health { get; set; } = 300;
        public int Strength { get; set; } = 3;
        public int Agility { get; set; } = 3;
        public int Intelligence { get; set; } = 0;
        public int Intuition { get; set; } = 3;
        public int Alchemy { get; set; } = 0;
        public int Energy { get; set; } = 10;

        // Производные
        public int PhysicalDamage { get; set; } = 10;
        public int MagicDamage { get; set; } = 5;
        public int DodgeChance { get; set; } = 5;
        public int CritChance { get; set; } = 5;
        public int HealPower { get; set; } = 5;

        // Инвентарь и экипировка
        public int BackpackCapacity { get; set; } = 5;
        public int WeaponId { get; set; } = 0;
        public int HelmetId { get; set; } = 0;
        public int ChestId { get; set; } = 0;
        public int PantsId { get; set; } = 0;
        public int BootsId { get; set; } = 0;
        public int Ring1Id { get; set; } = 0;
        public int Ring2Id { get; set; } = 0;
        public int NecklaceId { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();
    }
}