using GAM106.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GAM106.Configurations;

public class ClassConfiguration : IEntityTypeConfiguration<Class>
{
    public void Configure(EntityTypeBuilder<Class> builder)
    {
        builder.ToTable("Class");
        builder.HasKey(x => x.ClassId);
        builder.Property(x => x.ClassCode).IsRequired();
        builder.Property(x => x.ClassName).IsRequired();
        builder.HasIndex(x => x.ClassCode).IsUnique();

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.Classes)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
