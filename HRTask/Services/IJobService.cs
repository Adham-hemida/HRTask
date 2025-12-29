using HRTask.Models;
using HRTask.ViewModel;
using System.Threading.Tasks;

namespace HRTask.Services;

public interface IJobService
{
	List<Job> GetAll();
	Job? GetById(int id);
	Task Create(JobFormViewModel model);
	Task<Job?> Update(EditJobFormViewModel model);
	bool Delete(int id);

}
