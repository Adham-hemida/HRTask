using HRTask.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRTask.Data.DataSeeding;

public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
	public void Configure(EntityTypeBuilder<ApplicationUser> builder)
	{
		builder.HasData([
			new ApplicationUser
		{
			Id = "019855ea-fef6-7aea-a2ee-4e83500e2169",
			FirstName = "Hr",
			LastName = "Admin",
			UserName = "Admin@System.com",
			NormalizedUserName = "ADMIN@SYSTEM.COM",
			Email = "Admin@System.com",
			NormalizedEmail = "ADMIN@SYSTEM.COM",
			SecurityStamp = "0D4D736497244D628D7C32045E26BA51",
			ConcurrencyStamp = "019855ea-fef8-708d-ab80-da9da4ab679d",
			EmailConfirmed = true,
			PasswordHash = "AQAAAAIAAYagAAAAEBO9G2AMyOps4Kyu3TvdyZ8IpAs28HGLrSLRtG0Gx4gt0I1URsKwPSht2foSI5QU+A=="
		},
		new ApplicationUser
		{
			Id = "019b60ab-f30e-7b2f-8c6c-ab9dfabcbf03",
			FirstName = "adham",
			LastName = "said",
			UserName = "adham@test.com",
			NormalizedUserName = "ADHAM@TEST.COM",
			Email = "adham@test.com",
			NormalizedEmail = "ADHAM@TEST.COM",
			SecurityStamp = "4D617DA5C57F477AB7E0B08099409949",
			ConcurrencyStamp = "019b60ac-daf1-7827-b88f-6d1272dde135",
			EmailConfirmed = true,
			PasswordHash = "AQAAAAIAAYagAAAAEBDhk9Rf3aC+bKNMNOQ1DtDD0hbwY5apTyNkY/UwV6x7LwhyJ8K1pcp3XnrTwXpRXQ=="
		}
		]);
	}

	
	
}
