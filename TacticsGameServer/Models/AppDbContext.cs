using Microsoft.EntityFrameworkCore;

namespace TacticsGameServer.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<TeamBattle> TeamBattles { get; set; }
        public DbSet<BattlePlayer> BattlePlayers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Связь inventory → user
            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.User)
                .WithMany(u => u.Inventory)
                .HasForeignKey(i => i.UserId);

            // Связь inventory → item
            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Item)
                .WithMany()
                .HasForeignKey(i => i.ItemId);
        }
    }
}