using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using ThongKe.Models;
using Microsoft.AspNetCore.Http;

namespace ThongKe.Controllers
{
    public class LoginController : Controller
    {
        private readonly dbHandler _dbHandler;

        public LoginController(dbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(AuthRequest user)
        {
            int soLanDNSai = 0;
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("sessionDNSai")))
            {
                soLanDNSai = (int)HttpContext.Session.GetInt32("sessionDNSai");
            }
            ViewBag.ErrorMessage = null;
            if (soLanDNSai > 4)
            {
                ViewBag.ErrorMessage = "Bạn đã đăng nhập sai nhiều lần, vui lòng quay lại sau.";
                return View();
            }
            else
            {
                var resultLogin = _dbHandler.DBLogin(user);
                if (resultLogin == null)
                {
                    ViewBag.ErrorMessage = "Đăng nhập thất bại, lần số " + (int)(soLanDNSai + 1);
                    HttpContext.Session.SetInt32("sessionDNSai", soLanDNSai + 1);
                    //Console.WriteLine(HttpContext.Session.GetInt32("sessionDNSai"));
                    return View();
                }
                else
                {
                    HttpContext.Session.SetInt32("sessionDNSai", 0);
                    //Console.WriteLine(HttpContext.Session.GetInt32("sessionDNSai"));
                    var claims = new List<Claim> {
                        new Claim(ClaimTypes.NameIdentifier, resultLogin.MaNhanVien)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, "Login");
                    HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    return RedirectToAction("Index", "ThongKeNgoaiTru");
                }

            }
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            return RedirectToAction("index", "Login");
        }
    }
}
