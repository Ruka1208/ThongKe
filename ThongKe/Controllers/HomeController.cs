using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using ThongKe.Models;

namespace ThongKe.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public readonly dbHandler _dbhandler;

        public HomeController(ILogger<HomeController> logger, dbHandler dbhandler)
        {
            _logger = logger;
            _dbhandler = dbhandler;
        }

        public async Task<ActionResult<List<ThongKeNgoaiTru>>> Index()
        {
            try
            {
                var testDate = "2024-06-20"; // Chuỗi ngày
                ViewBag.TongHop = testDate;

                var TongHop = await _dbhandler.ThongKeTongHop(testDate);

                return View(TongHop);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
