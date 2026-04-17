using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext c;

        public LoginController(ApplicationDbContext context)
        {
            c = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(User user)
        {

            var BULUNANUSER = c.Users_.FirstOrDefault(x =>
            x.Username == user.Username && x.Password == user.Password
            );

            if (BULUNANUSER != null) //yani kullanıcı varsa
            {
                var claim = new List<Claim>
                {
                    new Claim(ClaimTypes.Name,BULUNANUSER.Username),
                    new Claim(ClaimTypes.Role,BULUNANUSER.Role)
                };

                var claimidentity = new ClaimsIdentity(claim, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimproperties = new AuthenticationProperties();

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimidentity), claimproperties);


                return RedirectToAction("Index", "Cars");
            }
            else //Kullanıcı Adı veya Şifre Hatalı
            {
                ViewBag.Mesaj = "Hatalı Kullanıcı veya Şifre";
                return View();
            }



        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }
    }
}