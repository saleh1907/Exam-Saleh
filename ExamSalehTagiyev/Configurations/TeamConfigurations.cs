using ExamSalehTagiyev.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSalehTagiyev.Configurations;

public class TeamConfigurations : IEntityTypeConfiguration<Team>
{ 
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
    }
}
