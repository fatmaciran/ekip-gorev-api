using EkipGorev.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace EkipGorev.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<SubTask> SubTasks => Set<SubTask>();
    public DbSet<StatusChange> StatusChanges => Set<StatusChange>();

    /// <summary>
    /// "Oku, kuralı denetle, yaz" adımlarını bölünmez yapar. SQLite sağlayıcısı transaction'ı BEGIN IMMEDIATE ile
    /// açar; yazma kilidi okumadan önce alındığı için ikinci istek, birincinin sonucunu görmeden karar veremez.
    /// </summary>
    public Task<IDbContextTransaction> BeginWriteTransactionAsync(CancellationToken ct) =>
        Database.BeginTransactionAsync(ct);

    protected override void ConfigureConventions(ModelConfigurationBuilder configuration)
    {
        configuration.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();

        // Enum'lar metin olarak saklanır; veritabanı ve ham SQL sorguları okunabilir kalır.
        configuration.Properties<UserRole>().HaveConversion<string>();
        configuration.Properties<TaskItemStatus>().HaveConversion<string>();
        configuration.Properties<TaskPriority>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Name).HasMaxLength(100);
            user.HasData(
                new User { Id = 1, Name = "Ayşe", Role = UserRole.Manager },
                new User { Id = 2, Name = "Mehmet", Role = UserRole.Member },
                new User { Id = 3, Name = "Zeynep", Role = UserRole.Member },
                new User { Id = 4, Name = "Can", Role = UserRole.Member });
        });

        modelBuilder.Entity<TaskItem>(task =>
        {
            task.Property(t => t.Title).HasMaxLength(TaskItem.TitleMaxLength);
            task.Property(t => t.Description).HasMaxLength(TaskItem.DescriptionMaxLength);
            task.HasOne(t => t.Assignee).WithMany().HasForeignKey(t => t.AssigneeId).OnDelete(DeleteBehavior.Restrict);
            task.HasMany(t => t.SubTasks).WithOne().HasForeignKey(s => s.TaskItemId);
            task.HasMany(t => t.StatusChanges).WithOne().HasForeignKey(c => c.TaskItemId);

            // İş yükü raporunun okuduğu bütün sütunları içerir; rapor görev tablosuna hiç gitmez.
            // İlk iki sütun, aktif görev sayımını ve kişi/durum filtresini de hızlandırır.
            task.HasIndex(t => new { t.AssigneeId, t.Status, t.DueDate, t.StartedAt, t.CompletedAt })
                .HasDatabaseName("IX_Tasks_Workload");
        });

        modelBuilder.Entity<SubTask>()
            .Property(s => s.Title).HasMaxLength(SubTask.TitleMaxLength);

        modelBuilder.Entity<StatusChange>()
            .HasOne(c => c.ChangedByUser).WithMany().HasForeignKey(c => c.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
