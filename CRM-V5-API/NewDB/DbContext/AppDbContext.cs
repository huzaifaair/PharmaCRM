using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Form> Forms { get; set; } = null!;
    public DbSet<Field> Fields { get; set; } = null!;
    public DbSet<FormField> FormFields { get; set; } = null!;
    public DbSet<FormSubmission> FormSubmissions { get; set; } = null!;
    public DbSet<FormSubmissionData> FormSubmissionData { get; set; } = null!;
    public DbSet<FieldOption> FieldOptions { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Approval> Approvals { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure auto-incrementing primary keys
        modelBuilder.Entity<Form>().Property(f => f.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<Field>().Property(f => f.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<FormField>().Property(ff => ff.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<FormSubmission>().Property(fs => fs.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<FormSubmissionData>().Property(fsd => fsd.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<FieldOption>().Property(fo => fo.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<User>().Property(u => u.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<Approval>().Property(a => a.Id).ValueGeneratedOnAdd();

        // Configure unique constraints and relationships
        modelBuilder.Entity<Field>()
            .HasIndex(f => f.FieldName)
            .IsUnique();

        modelBuilder.Entity<FieldOption>()
            .HasOne(fo => fo.Field)
            .WithMany(f => f.FieldOptions)
            .HasForeignKey(fo => fo.FieldId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormField>()
            .HasOne(ff => ff.Form)
            .WithMany(f => f.FormFields)
            .HasForeignKey(ff => ff.FormId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormField>()
            .HasOne(ff => ff.Field)
            .WithMany(f => f.FormFields)
            .HasForeignKey(ff => ff.FieldId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormSubmission>()
            .HasOne(fs => fs.Form)
            .WithMany(f => f.FormSubmissions)
            .HasForeignKey(fs => fs.FormId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormSubmissionData>()
            .HasOne(fsd => fsd.FormSubmission)
            .WithMany(fs => fs.FormSubmissionData)
            .HasForeignKey(fsd => fsd.SubmissionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormSubmissionData>()
            .HasOne(fsd => fsd.Field)
            .WithMany()
            .HasForeignKey(fsd => fsd.FieldId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormSubmissionData>()
            .HasOne(fsd => fsd.User)
            .WithMany(u => u.FormSubmissionData)
            .HasForeignKey(fsd => fsd.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Approval>()
            .HasOne(a => a.AssignedTo)
            .WithMany(u => u.AssignedApprovals)
            .HasForeignKey(a => a.UserIdAssignedTo)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Approval>()
            .HasOne(a => a.AssignedBy)
            .WithMany(u => u.CreatedApprovals)
            .HasForeignKey(a => a.UserIdAssignedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed data (auto-increment IDs will be handled by the database)
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "John Doe", Email = "johndoe@example.com" },
            new User { Id = 2, Name = "Jane Smith", Email = "janesmith@example.com" }
        );

        modelBuilder.Entity<Field>().HasData(
            new Field { Id = 1, FieldName = "First Name" },
            new Field { Id = 2, FieldName = "Last Name" },
            new Field { Id = 3, FieldName = "Email Address" }
        );

        modelBuilder.Entity<Form>().HasData(
            new Form { Id = 1, FormName = "Contact Us", Type = "Public" },
            new Form { Id = 2, FormName = "Feedback", Type = "Private" }
        );

        modelBuilder.Entity<FormField>().HasData(
            new FormField { Id = 1, FormId = 1, FieldId = 1 },
            new FormField { Id = 2, FormId = 1, FieldId = 2 },
            new FormField { Id = 3, FormId = 2, FieldId = 3 }
        );

        modelBuilder.Entity<FormSubmission>().HasData(
            new FormSubmission
            {
                Id = 1,
                FormId = 1,
                CreatedBy = 1,
                CreatedAt = DateTime.UtcNow,
                EntityId = 1,
                SubmittedBy = "John Doe"
            },
            new FormSubmission
            {
                Id = 2,
                FormId = 2,
                CreatedBy = 2,
                CreatedAt = DateTime.UtcNow,
                EntityId = 2,
                SubmittedBy = "Jane Smith"
            }
        );

        modelBuilder.Entity<FormSubmissionData>().HasData(
            new FormSubmissionData { Id = 1, SubmissionId = 1, FieldId = 1, UserId = 1, FieldValue = "John" },
            new FormSubmissionData { Id = 2, SubmissionId = 1, FieldId = 2, UserId = 1, FieldValue = "Doe" },
            new FormSubmissionData { Id = 3, SubmissionId = 2, FieldId = 3, UserId = 2, FieldValue = "janesmith@example.com" }
        );

        modelBuilder.Entity<FieldOption>().HasData(
            new FieldOption { Id = 1, Name = "Option 1", FieldId = 1 },
            new FieldOption { Id = 2, Name = "Option 2", FieldId = 1 },
            new FieldOption { Id = 3, Name = "Option 3", FieldId = 2 }
        );

        modelBuilder.Entity<Approval>().HasData(
            new Approval
            {
                Id = 1,
                FormSubmissionId = 1,
                UserIdAssignedTo = 1,
                UserIdAssignedBy = 2,
                IsApproved = true
            },
            new Approval
            {
                Id = 2,
                FormSubmissionId = 2,
                UserIdAssignedTo = 2,
                UserIdAssignedBy = 1,
                IsApproved = false
            }
        );
    }
}


