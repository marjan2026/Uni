 using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Jameaty.Models;
using Jameaty.Services;

namespace Jameaty.Pages
{
    public class AccountModel : PageModel
    {
      private readonly UserManager<ApplicationUser> _userManager;
private readonly SignInManager<ApplicationUser> _signInManager;
private readonly EmailService _emailService;
public AccountModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    EmailService emailService)
{
    _userManager = userManager;
    _signInManager = signInManager;
    _emailService = emailService;
}
        [BindProperty]
        public RegisterInput Register { get; set; } = new();
[BindProperty]
public LoginInput Login { get; set; } = new();
[BindProperty]
public string Email { get; set; } = string.Empty;
public class LoginInput
{
    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
        public class RegisterInput
        {
            public string FullName { get; set; } = string.Empty;
            public string UserName { get; set; } = string.Empty;
            public string UniversityNumber { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostForgotPasswordAsync()
{
    if (string.IsNullOrWhiteSpace(Email))
    {
        ModelState.AddModelError(string.Empty, "يرجى إدخال البريد الإلكتروني.");
        return Page();
    }

    var user = await _userManager.FindByEmailAsync(Email);
    Console.WriteLine(user == null ? "USER NOT FOUND" : "USER FOUND");

    if (user == null)
    {
        TempData["SuccessMessage"] =
            "إذا كان البريد مسجلًا، فستصلك تعليمات الاستعادة.";
        return RedirectToPage("/Account");
    }

    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

    var resetLink = Url.Page(
        "/ResetPassword",
        null,
        new { email = user.Email, token = token },
        Request.Scheme
    );

    var message = $@"
        <h2>استعادة كلمة المرور - جامعتي</h2>
        <p>اضغطي على الرابط التالي لإعادة تعيين كلمة المرور:</p>
        <a href='{resetLink}'>إعادة تعيين كلمة المرور</a>
    ";

    try
{
    await _emailService.SendEmailAsync(
        user.Email!,
        "استعادة كلمة المرور - جامعتي",
        message
    );

    Console.WriteLine("EMAIL SENT SUCCESSFULLY");
}
catch (Exception ex)
{
    Console.WriteLine("EMAIL ERROR: " + ex.ToString());
}

    TempData["SuccessMessage"] =
        "إذا كان البريد مسجلًا، فستصلك تعليمات الاستعادة.";

    return RedirectToPage("/Account");
}
       
public async Task<IActionResult> OnPostRegisterAsync()
{
    if (string.IsNullOrWhiteSpace(Register.Email))
    {
        ModelState.AddModelError(string.Empty, "يرجى إدخال البريد الإلكتروني.");
        return Page();
    }

    if (Register.Password != Register.ConfirmPassword)
    {
        ModelState.AddModelError(string.Empty, "كلمتا المرور غير متطابقتين.");
        return Page();
    }

    var user = new ApplicationUser
    {
        FullName = Register.FullName,
        UserName = Register.UserName,
        UniversityNumber = Register.UniversityNumber,
        Email = Register.Email.Trim()
    };

    var result = await _userManager.CreateAsync(user, Register.Password);

    if (result.Succeeded)
    {
        TempData["SuccessMessage"] = "تم إنشاء حسابك بنجاح!";
        return RedirectToPage("/Account");
    }

    foreach (var error in result.Errors)
    {
        ModelState.AddModelError(string.Empty, error.Description);
    }

    return Page();
}

        public async Task<IActionResult> OnPostLoginAsync()
{
     if (string.IsNullOrWhiteSpace(Login?.UserName) ||
    string.IsNullOrWhiteSpace(Login?.Password))
{
    ModelState.AddModelError(string.Empty, "يرجى إدخال اسم المستخدم وكلمة المرور.");
    return Page();
}
  var user = await _userManager.FindByNameAsync(Login.UserName);

if (user == null)
{
    ModelState.AddModelError(string.Empty, "لم يتم العثور على هذا الحساب.");
    return Page();
}

var passwordIsValid = await _userManager.CheckPasswordAsync(user, Login.Password);

if (!passwordIsValid)
{
    ModelState.AddModelError(string.Empty, "الحساب موجود، لكن كلمة المرور غير صحيحة.");
    return Page();
}
    var result = await _signInManager.PasswordSignInAsync(
        Login.UserName,
        Login.Password,
        isPersistent: false,
        lockoutOnFailure: false
    );

    if (result.Succeeded)
    {
        return RedirectToPage("/Index");
    }

    ModelState.AddModelError(string.Empty, "اسم المستخدم أو كلمة المرور غير صحيحة.");

    return Page();
}
public async Task<IActionResult> OnPostLogoutAsync()
{
    await _signInManager.SignOutAsync();

    return RedirectToPage("/Index");
}
    }
}