using HRTask.Services;
using HRTask.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRTask.Controllers;
[Authorize]
public class JobsController(IJobService jobService) : Controller
{
	private readonly IJobService _jobService = jobService;

	public IActionResult Index()
	{
		var jobs = _jobService.GetAll();
		return View(jobs);
	}

	[HttpGet]
	public IActionResult Detail(int id)
	{
		var job = _jobService.GetById(id);
		if (job == null)
			return NotFound();

		return View(job);
	}

	[HttpGet]
	[Authorize(Roles ="Amin")]
	public IActionResult Create()
	{	
		return View(nameof(Create));
	}

	[HttpPost]
	[Authorize(Roles = "Amin")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(JobFormViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(nameof(Create),model);
		}
		await _jobService.Create(model);
		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	[Authorize(Roles = "Amin")]
	public IActionResult Edit(int id)
	{
		var job = _jobService.GetById(id);

		if (job is null)
			return NotFound();

		EditJobFormViewModel viewModel = new()
		{
			Id = id,
			Title = job.Title,
			Description= job.Description
			
		};

		return View(viewModel);
	}

	[HttpPost]
	[Authorize(Roles = "Amin")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(EditJobFormViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var job = await _jobService.Update(model);

		if (job is null)
			return BadRequest();

		return RedirectToAction(nameof(Index));
	}


	[HttpGet]
	[Authorize(Roles = "Amin")]
	public IActionResult Delete(int id)
	{
		var job = _jobService.GetById(id);
		if (job == null) return NotFound();

		return View(job);
	}

	[HttpPost]
	[Authorize(Roles ="Amin")]
	[ValidateAntiForgeryToken]
	public IActionResult DeleteConfirmed(int id)
	{
		var isDeleted = _jobService.Delete(id);
		return isDeleted ? RedirectToAction("Index") : BadRequest();
	}
}
