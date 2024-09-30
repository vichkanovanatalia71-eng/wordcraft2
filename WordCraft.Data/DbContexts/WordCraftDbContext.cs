using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DataSeeds;
using WordCraft.Data.Models.Calls;
using WordCraft.Data.Models.Companies;
using WordCraft.Data.Models.Files;
using WordCraft.Data.Models.Notifications;
using WordCraft.Data.Models.Orders;
using WordCraft.Data.Models.Plans;
using WordCraft.Data.Models.Tags;
using WordCraft.Data.Models.Users;
using WordCraft.Data.Models.WorkSchedule;

namespace WordCraft.Data.DbContexts;

public class WordCraftDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserFile> UserFiles { get; set; }
    public DbSet<UserWorkSchedule> UserWorkSchedules { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<CompanyUser> CompanyUsers { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<CompanyWorkTime> CompanyWorkTimes { get; set; }
    public DbSet<WcTag> Tags { get; set; }
    public DbSet<CompanyTag> CompanyTags { get; set; }
    public DbSet<UserDeviceToken> UserDeviceTokens { get; set; }
    public DbSet<PlanRequest> PlanRequests { get; set; }
    public DbSet<TranslatorHistory> TranslatorHistories { get; set; }
    public DbSet<CallHistory> CallHistories { get; set; }
    public DbSet<Notification> Notification { get; set; }
    
    public WordCraftDbContext(DbContextOptions<WordCraftDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WordCraftDbContext).Assembly);
        
        modelBuilder.SeedRoles();
    }
}