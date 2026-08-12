using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EfCore.Config
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "2e21d70c-932a-4a89-8fbe-d149b03ac664",
                    Name = "Editor",
                    NormalizedName = "EDITOR",
                    ConcurrencyStamp = null
                },
                new IdentityRole
                {
                    Id = "fe077cca-e508-4915-9500-47d6f213bade",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = null
                },
                new IdentityRole
                {
                    Id = "e78fa0ae-eb06-467f-a6d4-86eaea21e2f8",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = null
                }

            );


        }
    }
}
