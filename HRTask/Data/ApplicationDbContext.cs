using HRTask.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace HRTask.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):IdentityDbContext<ApplicationUser>(options)
{
	public DbSet<Job> Jobs { get; set; }
	public DbSet<Applicant> Applicants { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(assembly: Assembly.GetExecutingAssembly());
		base.OnModelCreating(modelBuilder);
	}

}
