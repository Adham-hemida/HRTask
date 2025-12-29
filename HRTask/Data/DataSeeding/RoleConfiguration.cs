using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRTask.Data.DataSeeding;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
	public void Configure(EntityTypeBuilder<IdentityRole> builder)
	{
		builder.HasData([
				new IdentityRole{
				Id = "019855ea-fef8-708d-ab80-da9e81d2325c",
				Name = "Admin",
				NormalizedName = "ADMIN",
				ConcurrencyStamp ="019855ea-fef8-708d-ab80-da9f845c911f"
				},

				new IdentityRole{
				Id = "019855ea-fef8-708d-ab80-daa013145d98",
				Name = "Member",
				NormalizedName = "MEMBER",
				ConcurrencyStamp ="019855ea-fef8-708d-ab80-daa156960d15"
				}
				]);
			}
	}

