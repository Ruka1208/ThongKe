using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using ThongKe.Models;
using Microsoft.AspNetCore.Authorization;

namespace ThongKe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoiTruApiController : ControllerBase
    {
        private readonly dbHandler _dbHandler;

        public NoiTruApiController(dbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }

        [HttpGet("ThongKeNoiTru/{ngay}")]
        public async Task<ActionResult<List<ThongKeNgoaiTru>>> ThongKeNoiTru(string ngay)
        {
            try
            {
                var dieutritaikhoa = ngay;
                var thongke = await _dbHandler.ThongKeNoiTru(dieutritaikhoa);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("DieuTriTheoKhoa/{ngay}")]
        public async Task<ActionResult<List<ThongKeNgoaiTru>>> DieuTriTheoKhoa(string ngay)
        {
            try
            {
                var dieutritaikhoa = ngay;
                var thongke = await _dbHandler.BNDieuTriTheoKhoa(dieutritaikhoa);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("BieuDoCaMo/{ngay}/{ngayden}")]
        public async Task<ActionResult<List<ThongKeNgoaiTru>>> BieuDoCaMo(string ngay, string ngayden)
        {
            try
            {
                var thongke = await _dbHandler.SoCaMo(ngay, ngayden);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }



    }

}
