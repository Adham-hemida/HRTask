using System.ComponentModel.DataAnnotations;

namespace HRTask.ViewModel;

public class EditJobFormViewModel
{
	public int Id { get; set; }

	[Required]
	[MinLength(3, ErrorMessage = ("minmum length is 3 letter"))]
	[MaxLength(200, ErrorMessage = ("max length is 200"))]
	public string Title { get; set; } = string.Empty;

	[Required]
	[MaxLength(200)]
	public string Description { get; set; } = string.Empty;
}
