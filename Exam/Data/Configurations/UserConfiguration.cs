using Exam.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exam.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public const string AdminUserId = "9e58066f-d7ab-405f-9637-513808e8b9fa";
        public const string AdminEmail = "admin@esports.com";

        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Password: Admin123!
            builder.HasData(new User
            {
                Id = AdminUserId,
                UserName = AdminEmail,
                NormalizedUserName = AdminEmail.ToUpper(),
                Email = AdminEmail,
                NormalizedEmail = AdminEmail.ToUpper(),
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEM3pe8igR+kGkAMuCszDygOc4BmeF7dpc0MTMSPM6jshwwhrC5tS8ODbwQmb1Mf75Q==",
                SecurityStamp = "7a04b3cf-b558-4bdf-8ac6-cad4f6460104",
                ConcurrencyStamp = "c2f8a3e1-5d4b-4f6a-9e7c-1b2d3e4f5a6b",
                WalletBalance = 5000
            });
        }
    }
}
