using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Domain.Entities;
namespace TmsApi.Infrastructure.Configuration;

public class StudentConfiguration : IEntityTypeConfiguration<Student>{
    public void Configure(EntityTypeBuilder<Student> builder){
        builder.HasKey(s=>s.Id);
        builder.Property(s=>s.RegistrationNumber)
        .IsRequired()
        .HasMaxLength(20);

        builder.Property(s=>s.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s=>s.GPA)
               .HasPrecision(3,2);

        builder.HasIndex(s=>s. RegistrationNumber) 
        .IsUnique();
        builder.Property<DateTime>("LastUpdated")
         .IsConcurrencyToken();
        
    }
}