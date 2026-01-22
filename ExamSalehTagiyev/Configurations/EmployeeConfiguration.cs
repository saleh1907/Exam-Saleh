using ExamSalehTagiyev.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSalehTagiyev.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
        builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(1024);
        builder.Property(x => x.Position).IsRequired().HasMaxLength(1024);



        builder.HasOne(x => x.Team).WithMany(x => x.Employees).HasForeignKey(x => x.TeamId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);

    }
}
