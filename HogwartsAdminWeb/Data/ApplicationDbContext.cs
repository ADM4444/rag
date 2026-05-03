using HogwartsAdminWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HogwartsAdminWeb.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<HouseMessage> HouseMessages => Set<HouseMessage>();
    public DbSet<ChatbotMessage> ChatbotMessages => Set<ChatbotMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>().Property(u => u.House).HasConversion<string>().HasMaxLength(20);
        builder.Entity<HouseMessage>().Property(h => h.House).HasConversion<string>().HasMaxLength(20);
        builder.Entity<HouseMessage>().HasOne(h => h.User).WithMany().HasForeignKey(h => h.UserId);
    }
}
