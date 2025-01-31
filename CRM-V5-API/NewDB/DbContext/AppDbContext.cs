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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        // Configure Unique Constraints
        modelBuilder.Entity<Form>()
            .HasIndex(f => f.FormName)
            .IsUnique();

        modelBuilder.Entity<Field>(e =>
        {
            e.HasData(FieldSeeder.fields);
        });

        modelBuilder.Entity<Field>()
            .HasIndex(f => f.FieldName)
            .IsUnique();

        // Configure FormField Many-to-Many Relationship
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

            // Configure FormSubmission -> Form (Many-to-One)
            modelBuilder.Entity<FormSubmission>()
                .HasOne(fs => fs.Form)
                .WithMany(f => f.FormSubmissions)
                .HasForeignKey(fs => fs.FormId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FormSubmissionData -> FormSubmission (Many-to-One)
            modelBuilder.Entity<FormSubmissionData>()
                .HasOne(fsd => fsd.FormSubmission)
                .WithMany(fs => fs.FormSubmissionData)
                .HasForeignKey(fsd => fsd.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FormSubmissionData -> Field (Many-to-One)
            modelBuilder.Entity<FormSubmissionData>()
                .HasOne(fsd => fsd.Field)
                .WithMany()
                .HasForeignKey(fsd => fsd.FieldId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    // Seeder functions
   
}
