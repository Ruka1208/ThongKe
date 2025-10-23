using Microsoft.AspNetCore.Mvc;
using ThongKe.Models;
using System.Linq;

namespace ThongKe.Controllers
{
    public class BSPTController : Controller
    {
        private readonly dbHandler _dbHandler;

        public BSPTController(dbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SuDungYCu(string group = "default")
        {
            var listBSPT = _dbHandler.LayDSBSPT(group);
            ViewBag.listBSPT = listBSPT;
            ViewBag.group = group;
            return View();
        }
        public IActionResult DsYcTon(string group = "default")
        {
            var listBSPT = _dbHandler.LayDSYCTon(group);
            ViewBag.listBSPT = listBSPT;
            ViewBag.group = group;
            return View();
        }

        public IActionResult ChiTietYC(string code)
        {
            var listCTYC = _dbHandler.LayDSYCBS(code);
            ViewBag.listCTYC = listCTYC;
            ViewBag.codeYC = code;
            return View();
        }

        public IActionResult DsYcTonSapHet()
        {
            var listBSPT = _dbHandler.LayDSYCTon("1");
            var filterbyQD = listBSPT.Where(c => c.MaThuoc.Contains("Y240760")).ToList();
            ViewBag.listBSPT = filterbyQD;
            return View();
        }
    }
}
