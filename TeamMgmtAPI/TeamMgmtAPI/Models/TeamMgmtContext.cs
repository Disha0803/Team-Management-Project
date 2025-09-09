using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TeamMgmtAPI.Models;

public class TeamMgmtContext : IdentityDbContext<ApplicationUser>
{
    public TeamMgmtContext(DbContextOptions<TeamMgmtContext> options) : base(options)
    {
    }
    public DbSet<Game> Games => Set<Game>();
    public DbSet<PlayerJoinRequest> PlayerJoinRequests => Set<PlayerJoinRequest>();

    public DbSet<Team> Teams { get; set; }
    public DbSet<Player> Players { get; set; }



    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Example: configure relationships if needed
        builder.Entity<Game>()
            .HasMany(g => g.Teams)
            .WithOne(t => t.Game)
            .HasForeignKey(t => t.gameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Team>()
            .HasMany(t => t.Players)
            .WithOne(p => p.Team)
            .HasForeignKey(p => p.teamId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<PlayerJoinRequest>()
    .HasKey(r => r.RequestId);

        builder.Entity<PlayerJoinRequest>()
            .HasOne(r => r.Player)
            .WithMany() // you can add navigation collection if desired
            .HasForeignKey(r => r.PlayerId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
