using HRTask.Data;
using HRTask.Models;
using HRTask.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace HRTask.Services;

public class JobService(ApplicationDbContext context) : IJobService
{
	private readonly ApplicationDbContext _context = context;

	public List<Job> GetAll()
	{
		return _context.Jobs.ToList();
	}

	public Job? GetById(int id)
	{
		return _context.Jobs
			.AsNoTracking()
			.SingleOrDefault(g => g.Id == id);
	}

	public async Task Create(JobFormViewModel model)
	{
		Job job = new()
		{
			Title = model.Title,
			Description = model.Description
		};
		_context.Jobs.Add(job);
		_context.SaveChanges();
	}

	public async Task<Job?> Update(EditJobFormViewModel model)
	{
		var job = _context.Jobs
			.SingleOrDefault(g => g.Id == model.Id);

		if (job is null)
			return null;
		
		job.Title = model.Title;
		job.Description = model.Description;
		
		await _context.SaveChangesAsync();

		return job;
	}


	public bool Delete(int id)
	{
		var isDeleted = false;

		var job = _context.Jobs.Find(id);

		if (job is null)
			return isDeleted;

		_context.Remove(job);
		_context.SaveChanges();
		isDeleted = true;
		
		return isDeleted;
	}
}
