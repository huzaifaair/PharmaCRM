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
    public DbSet<FormSubmissionSelection> FormSubmissionSelection { get; set; } = null!;

    //Doctor Fields
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Designation> Designations { get; set; }
    public DbSet<Classification> Classifications { get; set; }
    public DbSet<DoctorLocation> DoctorLocations { get; set; }
    public DbSet<Qualification> Qualifications { get; set; }
    public DbSet<Speciality> Specialities { get; set; }
    public DbSet<DoctorAttachment> DoctorAttachments { get; set; }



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
        modelBuilder.Entity<FormSubmissionSelection>().Property(a => a.Id).ValueGeneratedOnAdd();
        //
        modelBuilder.Entity<Doctor>().Property(a => a.DoctorId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Qualification>().Property(a => a.Qid).ValueGeneratedOnAdd();
        modelBuilder.Entity<DoctorLocation>().Property(a => a.LocationId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Classification>().Property(a => a.Cid).ValueGeneratedOnAdd();
        modelBuilder.Entity<Designation>().Property(a => a.Did).ValueGeneratedOnAdd();
        modelBuilder.Entity<Speciality>().Property(a => a.Sid).ValueGeneratedOnAdd();
        modelBuilder.Entity<DoctorAttachment>().Property(a => a.AttachmentId).ValueGeneratedOnAdd();



        // Configure unique constraints and relationships

        modelBuilder.Entity<FieldOption>()
            .HasOne(fo => fo.Field)
            .WithMany(f => f.FieldOptions)
            .HasForeignKey(fo => fo.FieldId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Field>()
            .HasIndex(f => f.FieldName)
            .IsUnique();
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


        modelBuilder.Entity<FormSubmissionSelection>()
 .HasOne(fss => fss.FormSubmission)
 .WithMany(fs => fs.FormSubmissionSelections)
 .HasForeignKey(fss => fss.SelectedValueId)
 .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormSubmissionSelection>()
            .HasOne(fss => fss.SelectedValue)
            .WithMany(fsd => fsd.FormSubmissionSelections)
            .HasForeignKey(fss => fss.SelectedValueId)
            .OnDelete(DeleteBehavior.Cascade);

        // Doctor -> Designation (One-to-Many)
        modelBuilder.Entity<Doctor>()
            .HasOne<Designation>()
            .WithMany()
            .HasForeignKey(d => d.Did)
            .OnDelete(DeleteBehavior.Restrict);

        // Doctor -> Classification (One-to-Many)
        modelBuilder.Entity<Doctor>()
            .HasOne<Classification>()
            .WithMany()
            .HasForeignKey(d => d.Cid)
            .OnDelete(DeleteBehavior.Restrict);

        // Doctor -> Qualification (One-to-Many)
        modelBuilder.Entity<Doctor>()
            .HasOne<Qualification>()
            .WithMany()
            .HasForeignKey(d => d.Qid)
            .OnDelete(DeleteBehavior.Restrict);

        // Doctor -> Speciality (One-to-Many)
        modelBuilder.Entity<Doctor>()
            .HasOne<Speciality>()
            .WithMany()
            .HasForeignKey(d => d.Sid)
            .OnDelete(DeleteBehavior.Restrict);

        // Doctor -> DoctorLocation (One-to-Many)
        modelBuilder.Entity<DoctorLocation>()
            .HasOne<Doctor>()
            .WithMany()
            .HasForeignKey(dl => dl.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Doctor Entity
        modelBuilder.Entity<Doctor>()
            .HasKey(d => d.DoctorId); // Primary Key

        // Configure DoctorAttachment Entity
        modelBuilder.Entity<DoctorAttachment>()
            .HasKey(da => da.AttachmentId); // Primary Key

        modelBuilder.Entity<DoctorAttachment>()
            .HasOne(da => da.Doctor)  // Relationship with Doctor
            .WithMany(d => d.DoctorAttachments) // One doctor can have many attachments
            .HasForeignKey(da => da.DoctorId)  // Foreign Key
            .OnDelete(DeleteBehavior.Cascade); // If a doctor is deleted, attachments should also be deleted


        modelBuilder.Entity<User>().HasData(
           new User { Id = 1, Name = "John Doe", Email = "johndoe@example.com" },
           new User { Id = 2, Name = "Jane Smith", Email = "janesmith@example.com" }
       );

        // Seed Forms
        modelBuilder.Entity<Form>().HasData(
            new Form { Id = 1, FormName = "General", Type = "Public" },
            new Form { Id = 2, FormName = "Medical", Type = "Private" },
                new Form { Id = 3, FormName = "Doctor", Type = "Private" }// New Doctor Form


        );

        modelBuilder.Entity<Field>().HasData(
    new Field { Id = 1, FieldName = "Name", FieldType = "Text" },
    new Field { Id = 2, FieldName = "PhoneNo", FieldType = "Text" },
    new Field { Id = 3, FieldName = "CNICNo", FieldType = "Text" },
    new Field { Id = 4, FieldName = "Gender", FieldType = "Dropdown" },
    new Field { Id = 5, FieldName = "PMDCNo", FieldType = "Text" },
    new Field { Id = 6, FieldName = "Designation", FieldType = "Dropdown" },
    new Field { Id = 7, FieldName = "Qualification", FieldType = "Text" },
    new Field { Id = 8, FieldName = "Specialty", FieldType = "Dropdown" },
    new Field { Id = 9, FieldName = "Brick", FieldType = "Dropdown" },
    new Field { Id = 10, FieldName = "Address", FieldType = "Text" },
    new Field { Id = 11, FieldName = "SetupLocationOnMap", FieldType = "Text" },
    new Field { Id = 12, FieldName = "City", FieldType = "Dropdown" },
    new Field { Id = 13, FieldName = "Class", FieldType = "Dropdown" },
    new Field { Id = 14, FieldName = "Frequency", FieldType = "Dropdown" },
    new Field { Id = 15, FieldName = "Attachment1", FieldType = "Attachment" },
    new Field { Id = 16, FieldName = "Attachment2", FieldType = "Attachment" }
       );
      
        

        // Seed FormFields (Form-Field Relationships)
        modelBuilder.Entity<FormField>().HasData(
            new FormField { Id = 1, FormId = 1, FieldId = 1 },
            new FormField { Id = 2, FormId = 1, FieldId = 2 },
            new FormField { Id = 3, FormId = 2, FieldId = 3 },

              //Doctor
    new FormField { Id = 4, FormId = 3, FieldId = 1 },
    new FormField { Id = 5, FormId = 3, FieldId = 2 },
    new FormField { Id = 6, FormId = 3, FieldId = 3 },
    new FormField { Id = 7, FormId = 3, FieldId = 4 },
    new FormField { Id = 8, FormId = 3, FieldId = 5 },
    new FormField { Id = 9, FormId = 3, FieldId = 6 },
    new FormField { Id = 10, FormId = 3, FieldId = 7 },
    new FormField { Id = 11, FormId = 3, FieldId = 8 },
    new FormField { Id = 12, FormId = 3, FieldId = 9 },
    new FormField { Id = 13, FormId = 3, FieldId = 10 },
    new FormField { Id = 14, FormId = 3, FieldId = 11 },
    new FormField { Id = 15, FormId = 3, FieldId = 12 },
    new FormField { Id = 16, FormId = 3, FieldId = 13 },
    new FormField { Id = 17, FormId = 3, FieldId = 14 },
    new FormField { Id = 18, FormId = 3, FieldId = 15 },
    new FormField { Id = 19, FormId = 3, FieldId = 16 }
        );

        // Seed FormSubmissions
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

        // Seed FormSubmissionData
        modelBuilder.Entity<FormSubmissionData>().HasData(
            new FormSubmissionData { Id = 1, SubmissionId = 1, FieldId = 1, UserId = 1, FieldValue = "John" },
            new FormSubmissionData { Id = 2, SubmissionId = 1, FieldId = 2, UserId = 1, FieldValue = "Doe" },
            new FormSubmissionData { Id = 3, SubmissionId = 2, FieldId = 3, UserId = 2, FieldValue = "janesmith@example.com" }
        );

        // Seed FormSubmissionSelection
        modelBuilder.Entity<FormSubmissionSelection>().HasData(
            new FormSubmissionSelection { Id = 1, SubmissionId = 1, FieldId = 1 },
            new FormSubmissionSelection { Id = 2, SubmissionId = 1, FieldId = 2 }
        );

        // Seed FieldOptions
        modelBuilder.Entity<FieldOption>().HasData(
            new FieldOption { Id = 1, Name = "Option 1", FieldId = 1 },
            new FieldOption { Id = 2, Name = "Option 2", FieldId = 1 },
            new FieldOption { Id = 3, Name = "Option 3", FieldId = 2 }
        );

        // Seed Approvals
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


