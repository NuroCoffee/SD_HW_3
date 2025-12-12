using Microsoft.EntityFrameworkCore;

internal sealed class AppDbContext : DbContext
{
    public DbSet<Work> Works { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Work>(e =>
        {
            e.HasKey(c => c.Id);

            e.Property(c => c.Id)
            .ValueGeneratedOnAdd()
            .IsRequired();

            e.Property(c => c.StudentName)
            .IsRequired();

            e.Property(c => c.WorkNum)
            .IsRequired();

            e.Property(c => c.FilePath)
            .IsRequired();

            e.Property(c => c.FileHash)
            .HasConversion(
                v => v.Value,
                v => new FileHash(v))
            .IsRequired();

            e.Property(c => c.SubmissionTime)
            .IsRequired();

            e.Property(c => c.Status)
            .HasConversion<string>()
            .IsRequired();

            e.Property(c => c.IsPlagiarism)
            .IsRequired(false);

            e.Property(c => c.AnalyzedAt)
            .IsRequired(false);

            e.Property(c => c.CloudUrl)
            .IsRequired(false);

            e.HasIndex(c => c.WorkNum);

            e.HasIndex(c => new { c.WorkNum, c.SubmissionTime });
        });
    }
}