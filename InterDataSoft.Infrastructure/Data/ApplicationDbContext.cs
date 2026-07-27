namespace InterDataSoft.Infrastructure.Data;

using InterDataSoft.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration Company
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(c => c.IdCompany);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
        });

        // Configuration User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.IdUser);
            entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired().HasConversion<int>();
            entity.Property(u => u.IsActive).HasDefaultValue(true);

            entity.HasOne(u => u.Company)
                  .WithMany(c => c.Users)
                  .HasForeignKey(u => u.CompanyId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasData(
                new User
                {
                    IdUser = 1,
                    FirstName = "Admin",
                    LastName = "System",
                    Email = "admin@interdatasoft.com",
                    PasswordHash = BCrypt.HashPassword("Admin123!"),
                    Role = UserRole.Admin,
                    IsActive = true
                },
                new User
                {
                    IdUser = 2,
                    FirstName = "Agent",
                    LastName = "Support",
                    Email = "support@interdatasoft.com",
                    PasswordHash = BCrypt.HashPassword("Support123!"),
                    Role = UserRole.Support,
                    IsActive = true
                }
            );
        });

        // Configuration Ticket
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.IdTicket);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).IsRequired();
            entity.Property(t => t.Status).HasConversion<int>();
            entity.Property(t => t.Priority).HasConversion<int>();

            entity.HasOne(t => t.CreatedBy)
                  .WithMany()
                  .HasForeignKey(t => t.CreatedById)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.AssignedTo)
                  .WithMany()
                  .HasForeignKey(t => t.AssignedToId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Company)
                  .WithMany()
                  .HasForeignKey(t => t.CompanyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuration TicketComment
        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.HasKey(c => c.IdComment);
            entity.Property(c => c.Message).IsRequired();

            entity.HasOne(c => c.Ticket)
                  .WithMany(t => t.Comments)
                  .HasForeignKey(c => c.TicketId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.User)
                  .WithMany()
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}