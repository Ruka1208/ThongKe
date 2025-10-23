using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using ThongKe.Models;
using Microsoft.AspNetCore.Authorization;

namespace ThongKe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DangNhapApiController : ControllerBase
    {
        private readonly dbHandler _dbHandler;

        public DangNhapApiController(dbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(AuthRequest user)
        {
            int soLanDNSai = 0;
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("sessionDNSai")))
            {
                soLanDNSai = (int)HttpContext.Session.GetInt32("sessionDNSai");
            }
            if (soLanDNSai > 4)
            {
                return BadRequest("Bạn đã đăng nhập sai nhiều lần, vui lòng quay lại sau.");
            }
            else
            {
                var resultLogin = _dbHandler.DBLogin(user);
                if (resultLogin == null)
                {
                    HttpContext.Session.SetInt32("sessionDNSai", soLanDNSai + 1);
                    //Console.WriteLine(HttpContext.Session.GetInt32("sessionDNSai"));
                    return BadRequest("Đăng nhập thất bại, lần số " + (int)(soLanDNSai + 1));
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

                    return RedirectToAction("ThongTinNgoaiTru", "index");
                }

            }
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            return RedirectToAction("index", "auth");
        }
    }
}
