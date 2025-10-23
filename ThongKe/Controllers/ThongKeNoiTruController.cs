using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ThongKe.Controllers
{
    [Authorize]
    public class ThongKeNoiTruController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
