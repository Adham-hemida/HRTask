using System.ComponentModel.DataAnnotations;

namespace HRTask.ViewModel;

public class LoginUserViewModel
{
	[EmailAddress]
	public string Email { get; set; }

	[DataType(DataType.Password)]
	public string Password { get; set; }
}
