using HRTask.Models;
using HRTask.ViewModel;

namespace HRTask.Services;

public interface IApplicantService
{
	IEnumerable<Applicant> GetAll();
	Applicant? GetById(int id);
	Task Create(ApplicantFormViewModel model);
	Task<Applicant?> Update(EditApplicantFormViewModel model);
	bool Delete(int id);
}
