using HRTask.Models;
using System.ComponentModel.DataAnnotations;

namespace HRTask.ViewModel;

public class EditApplicantFormViewModel
{
	public int Id { get; set; }

	[Display(Name = ("Full Name"))]
	[MinLength(3, ErrorMessage = ("min length should be bigger than 3"))]
	[MaxLength(100, ErrorMessage = ("mav length should be less than 3"))]
	public string FullName { get; set; } = string.Empty;

	[Display(Name = "Job")]
	public int JobId { get; set; }


	[EmailAddress]
	public string Email { get; set; } = string.Empty;

	public string? Address { get; set; }

	public string Phone { get; set; } = string.Empty;

	public string? currentCv { get; set; }

	[Display(Name = ("CV"))]
	public IFormFile? CvURL { get; set; }
}
