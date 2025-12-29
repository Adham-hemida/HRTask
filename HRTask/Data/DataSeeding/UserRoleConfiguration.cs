using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace HRTask.Data.DataSeeding;

public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
{
	public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
	{
		// Default Data
		builder.HasData([
			new IdentityUserRole<string>
		{
			UserId = "019855ea-fef6-7aea-a2ee-4e83500e2169",
			RoleId = "019855ea-fef8-708d-ab80-da9e81d2325c"
		},
			new IdentityUserRole<string>
		{
			UserId = "019b60ab-f30e-7b2f-8c6c-ab9dfabcbf03",
			RoleId = "019855ea-fef8-708d-ab80-daa013145d98"
		}
		]);
	}
}