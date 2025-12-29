using HRTask.Data;
using HRTask.Models;
using HRTask.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace HRTask.Services;

public class ApplicantService(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment) : IApplicantService
{
	private readonly ApplicationDbContext _context = context;
	private readonly string _filePath = $"{webHostEnvironment.WebRootPath}/Files";

	public IEnumerable<Applicant> GetAll()
	{
		return _context.Applicants
			.Include(x=>x.Job)
			.AsNoTracking()
			.ToList();
	}

	public Applicant? GetById(int id)
	{
		return _context.Applicants
			.Include(g => g.Job)
			.AsNoTracking()
			.SingleOrDefault(g => g.Id == id);
	}

	public async Task Create(ApplicantFormViewModel model)
	{
		var cvName = await SaveCover(model.CvURL);
		Applicant applicant = new() { 
			FullName=model.FullName,
			Address=model.Address,
			Phone=model.Phone,
			Email=model.Email,
			CvURL = cvName,
			JobId=model.JobId	
		};

		_context.Applicants.Add(applicant);
		_context.SaveChanges();
	}

	public async Task<Applicant?> Update(EditApplicantFormViewModel model)
	{
		var applicant = _context.Applicants
			.Include(g => g.Job)
			.SingleOrDefault(g => g.Id == model.Id);

		if (applicant is null)
			return null;

		if (model.CvURL != null)
		{
			var cvName = await SaveCover(model.CvURL);
			applicant.CvURL = cvName;
		}

		applicant.Phone= model.Phone;
		applicant.Email= model.Email;
		applicant.FullName= model.FullName;
		applicant.JobId= model.JobId;
		applicant.Address= model.Address;
		await _context.SaveChangesAsync();

          return applicant;
	}

	public bool Delete(int id)
	{
		var isDeleted = false;

		var applicant = _context.Applicants.Find(id);

		if (applicant is null)
			return isDeleted;

		_context.Remove(applicant);
		var effectedRows = _context.SaveChanges();

		if (effectedRows > 0)
		{
			isDeleted = true;

			var cover = Path.Combine(_filePath, applicant.CvURL);
			File.Delete(cover);
		}
		return isDeleted;
	}

	private async Task<string> SaveCover(IFormFile cover)
	{
		var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";

		var path = Path.Combine(_filePath, coverName);

		using var stream = File.Create(path);
		await cover.CopyToAsync(stream);

		return coverName;
	}
}
