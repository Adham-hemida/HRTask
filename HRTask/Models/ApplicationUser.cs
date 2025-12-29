using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HRTask.Models;

public class ApplicationUser : IdentityUser
{
	[Length(3,50)]
	public string FirstName { get; set; } = string.Empty;
	[Length(3, 50)]
	public string LastName { get; set; } = string.Empty;
	public string? Address { get; set; }
}
