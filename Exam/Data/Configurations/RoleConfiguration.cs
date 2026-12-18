using Exam.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exam.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public const string AdministratorRoleId = "1db653cc-9b44-4616-9e90-dde95018e415";
        public const string UserRoleId = "e5813707-b718-4eec-9cdc-b2be4034955a";

        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = AdministratorRoleId,
                    Name = RoleNames.Administrator,
                    NormalizedName = RoleNames.Administrator.ToUpper(),
                    ConcurrencyStamp = "3b04c634-f827-41af-9515-bee7c14a4588"
                },
                new IdentityRole
                {
                    Id = UserRoleId,
                    Name = RoleNames.User,
                    NormalizedName = RoleNames.User.ToUpper(),
                    ConcurrencyStamp = "b16f7f3d-bff6-472d-9bc6-539fcf9ae56c"
                }
            );
        }
    }
}
