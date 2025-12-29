using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRTask.Models;

public class Applicant
{
	public int Id { get; set; }

	[Required]
	[Display(Name =("Full Name"))]
	[Length(3,100,ErrorMessage =("Name should be range 3 to 100"))]
	public string FullName { get; set; }=string.Empty;

	[Required]
	[EmailAddress]
	public string Email { get; set; } = string.Empty;

	public string? Address { get; set; }

	[Required]
	public string Phone { get; set; } = string.Empty;

	[RegularExpression(@"\w+\.(pdf)", ErrorMessage = "Cv must Be pdf")]
	public string CvURL { get; set; } = string.Empty;
	
	[ForeignKey("Job")]
	[Display(Name = "Job")]
	public int JobId { get; set; }  
	public Job Job { get; set; }


}
