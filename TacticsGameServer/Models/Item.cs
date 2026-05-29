namespace TacticsGameServer.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ItemType { get; set; } // weapon, helmet, consumable, card и т.д.

        public int BonusHealth { get; set; } = 0;
        public int BonusStrength { get; set; } = 0;
        public int BonusAgility { get; set; } = 0;
        public int BonusIntelligence { get; set; } = 0;
        public int BonusIntuition { get; set; } = 0;
        public int BonusAlchemy { get; set; } = 0;
        public int BonusEnergy { get; set; } = 0;

        public int MaxEquipped { get; set; } = 1;
        public bool IsUnique { get; set; } = false;

        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
