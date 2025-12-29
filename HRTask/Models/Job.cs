using System.ComponentModel.DataAnnotations;

namespace HRTask.Models;

public class Job
{
	public int Id { get; set; }

	[Required]
	[Length(3,50,ErrorMessage =("Title should between 3 and 50"))]
	public string Title { get; set; }=string.Empty;

	[Required]
	[MaxLength(200)]
	public string Description { get; set; } = string.Empty;

	public List<Applicant> Applicants { get; set; } = [];
}
