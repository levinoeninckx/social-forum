using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialForum.Api.Domain.Models;

namespace SocialForum.Api.Infrastructure.EntityConfigurations;

public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasIndex(u => u.NormalizedUserName)
            .HasDatabaseName("UserNameIndex")
            .IsUnique();

        builder.Property(u => u.UserName)
            .HasMaxLength(64)
            .IsRequired();
        
        builder.Property(u => u.NormalizedUserName)
            .HasMaxLength(64)
            .IsRequired();

        builder
            .Ignore(u => u.PhoneNumber)
            .Ignore(u => u.PhoneNumberConfirmed)
            .Ignore(u => u.TwoFactorEnabled)
            .Ignore(u => u.LockoutEnd)
            .Ignore(u => u.LockoutEnabled)
            .Ignore(u => u.AccessFailedCount);
    }
}