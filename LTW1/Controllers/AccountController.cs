using LTW1.Models;
using LTW1.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;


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
    }
}
    

