using HRTask.Models;
using HRTask.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRTask.Controllers;
public class AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager) : Controller
{
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

	[HttpGet]
	public IActionResult Login()
	{
		return View("Login");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> SaveLogin(LoginUserViewModel userViewModel)
	{
		if (ModelState.IsValid == true)
		{
			
			ApplicationUser? appUser = await _userManager.FindByEmailAsync(userViewModel.Email);
			if (appUser is not null)
			{
				bool found =
					 await _userManager.CheckPasswordAsync(appUser, userViewModel.Password);
				if (found == true)
				{
					List<Claim> Claims = new List<Claim>();
					Claims.Add(new Claim("UserAddress", appUser.Address??""));

					await _signInManager.SignInWithClaimsAsync(appUser, false, Claims);
					return RedirectToAction("Index", "Jobs");
				}

			}
			ModelState.AddModelError("", "Email OR Password wrong");
			
		}
		return View("Login", userViewModel);
	}

	public async Task<IActionResult> SignOut()
	{
		await _signInManager.SignOutAsync();
		return View("Login");
	}

}
