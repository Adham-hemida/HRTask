using HRTask.Services;
using HRTask.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRTask.Controllers;
[Authorize]
public class ApplicantsController(IApplicantService applicantService, IJobService jobService) : Controller
{
	private readonly IApplicantService _applicantService = applicantService;
	private readonly IJobService _jobService = jobService;

	public IActionResult Index()
	{
		var applicants = _applicantService.GetAll();
		return View(applicants);
	}

	[HttpGet]
	public IActionResult Create()
	{
		ViewData["JobsList"] = _jobService.GetAll();
		return View(nameof(Create));
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(ApplicantFormViewModel model)
	{
		if (!ModelState.IsValid)
		{
			ViewData["JobsList"] = _jobService.GetAll();
			return View(nameof(Create));
		}
		await _applicantService.Create(model);
		return RedirectToAction(nameof(Index));
	}


	[HttpGet]
	public IActionResult Edit(int id)
	{
		var applicant = _applicantService.GetById(id);

		if (applicant is null)
			return NotFound();
		ViewData["JobsList"] = _jobService.GetAll();

		EditApplicantFormViewModel viewModel = new()
		{
			Id = id,
			Address = applicant.Address,
			currentCv=applicant.CvURL,
			FullName = applicant.FullName,
			Email = applicant.Email,
			Phone=applicant.Phone,
			JobId=applicant.JobId
		};

		return View(viewModel);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(EditApplicantFormViewModel model)
	{
		if (!ModelState.IsValid)
		{
			ViewData["JobsList"] = _jobService.GetAll();
			return View(model);
		}

		var game = await _applicantService.Update(model);

		if (game is null)
			return BadRequest();

		return RedirectToAction(nameof(Index));
	}


	[Authorize(Roles = "Admin")]
	[HttpGet]
	public IActionResult Delete(int id)
	{
		var applicant = _applicantService.GetById(id);
		if (applicant == null) return NotFound();

		return View(applicant); 
	}


	[Authorize(Roles = "Admin")]
	[HttpPost]
	public IActionResult DeleteConfirmed(int id)
	{
		var isDeleted = _applicantService.Delete(id);
		return isDeleted ? RedirectToAction("Index") : BadRequest();
	}



}
