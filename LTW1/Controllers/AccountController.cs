using LTW1.Models;
using LTW1.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;


namespace LTW1.Controllers
{
    public class AccountController : Controller
    {
        private readonly PrdContext _context;

        public AccountController(PrdContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userExisting = _context.Users.FirstOrDefault(u => u.Email == model.Email.Trim());
                if (userExisting != null)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }
                else
                {
                    var user = new User
                    {
                        FullName = model.FullName,
                        Email = model.Email,
                        Password = model.Password,
                        IsAdmin = false,
                        RegisterDate = DateTime.Now,

                    };
                    _context.Users.Add(user);
                    _context.SaveChanges();

                    return RedirectToAction("Index", "Home");
                }
            }
            return View(model);
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
       

        public async Task<IActionResult>Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError("Email", "Email không tồn tại");
                return View(model);
            }
            if (user.Password != model.Password.Trim())
            {
                ModelState.AddModelError("Password", "Mật khẩu không đúng");
                return View(model);
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email!),
                new Claim(ClaimTypes.Email, user.Email ?? user.Email),
                new Claim("UserId", user.Id.ToString()),
                new Claim("IsAdmin", user.IsAdmin.ToString())
             };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return RedirectToAction("Index", "Home");

        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
    

