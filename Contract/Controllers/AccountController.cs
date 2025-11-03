using DataAccess.Models;
using DataAccess.Services;
using DataAccess.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Contract.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<AccountController> _logger;
        private readonly IDepartmentService _departmentService;

        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ILogger<AccountController> logger, IDepartmentService departmentService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _departmentService = departmentService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .Select(u => new UserListViewModel
                {
                    Id = u.Id,
                    PersonnelId = u.PersonnelId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    //Email = u.Email,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return View(users);
        }


        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var resault = await _signInManager.PasswordSignInAsync(model.PersonnelId, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (resault.Succeeded)
                {
                    _logger.LogInformation("خوش آمدید!!");
                    return LocalRedirect(returnUrl);
                }
                if (resault.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
                }
                if (resault.IsLockedOut)
                {
                    _logger.LogWarning("حساب کاربری شما مسدود شده است.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "ورود ناموفق.!!!");
                    return View(model);
                }
            }
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("خروج با موفقیت انجام شد.");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        //[Authorize]
        public async Task<IActionResult> Create()
        {
            await PopulateDepartmentsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize]

        public async Task<IActionResult> Create(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.PersonnelId,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PersonnelId = model.PersonnelId,
                    DepartmentId = model.DepartmentId,
                    Email = model.PersonnelId,
                    IsActive = model.IsActive

                };

                await PopulateDepartmentsAsync(model.DepartmentId);

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    //await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation("کاربر جدید با موفقیت ثبت شد.!!");
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                PersonnelId = user.PersonnelId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    return NotFound();
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PersonnelId = model.PersonnelId;
                user.UserName = model.PersonnelId;
                user.Email = model.PersonnelId;
                user.IsActive = model.IsActive;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    _logger.LogInformation("اطلاعات کاربر با موفقیت ویرایش شد.");
                    return RedirectToAction("Index");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        // تغییر رمز عبور
        [HttpGet]
        public async Task<IActionResult> ChangePassword(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new ChangePasswordViewModel
            {
                UserId = user.Id,
                PersonnelId = user.PersonnelId,
                FullName = $"{user.FirstName} {user.LastName}"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    return NotFound();
                }

                // حذف رمز عبور قبلی و تنظیم رمز جدید
                var removeResult = await _userManager.RemovePasswordAsync(user);
                if (removeResult.Succeeded)
                {
                    var addResult = await _userManager.AddPasswordAsync(user, model.NewPassword);
                    if (addResult.Succeeded)
                    {
                        _logger.LogInformation("رمز عبور کاربر با موفقیت تغییر یافت.");
                        return RedirectToAction("Index");
                    }
                    foreach (var error in addResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
                else
                {
                    foreach (var error in removeResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View(model);
        }


        private async Task PopulateDepartmentsAsync(string? selectedId = null, CancellationToken ct = default)
        {
            var departments = await _departmentService.GetAllDepartment(ct);
            ViewData["DepartmentId"] = new SelectList(departments, "Id", "DepartmentName", selectedId);
        }

    }
}
