using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using ThongKe.Models;

namespace ThongKe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BSPTApiController : ControllerBase
    {
        private readonly dbHandler _dbHandler;

        public BSPTApiController(dbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }

        [HttpGet("YCu/{ngay}")]
        public ActionResult SuDungYCU(string group)
        {
            try
            {
                var tongHopDate = group;
                var thongke = _dbHandler.LayDSBSPT(tongHopDate);
   
                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }
    }
}
