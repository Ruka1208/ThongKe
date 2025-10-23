using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using ThongKe.Models;
using Microsoft.AspNetCore.Authorization;

namespace ThongKe.Controllers
{
    [Authorize]
    public class ThongKeNgoaiTruController : Controller
    {
        public readonly dbHandler _dbhandler;

        public ThongKeNgoaiTruController(dbHandler dbhandler)
        {
            _dbhandler = dbhandler;

        }

        public async Task<ActionResult<List<ThongKeNgoaiTru>>> Index()
        {
            try
            {
                var testDate = new DateTime(2024, 6, 20);
                var TongHop = await _dbhandler.ThongKeTongHop(testDate.ToString("yyyy-MM-dd")); // Chuyển đổi DateTime thành chuỗi ở đây
                ViewBag.TongHop = testDate;
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
            return View();

        }

        public IActionResult PhongKham() 
        {
            return View();  
        }
    }
}
