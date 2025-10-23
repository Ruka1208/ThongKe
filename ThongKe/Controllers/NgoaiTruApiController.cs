using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ThongKe.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;



namespace ThongKe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NgoaiTruApiController : Controller
    {
        private readonly dbHandler _dbHandler;

        public NgoaiTruApiController(dbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }

        [HttpGet("ThongKeNgoaiTru/{ngay}")]
        public async Task<ActionResult<List<ThongKeNgoaiTru>>> ThongKeTongHop(string ngay)
        {
            try
            {
                var tongHopDate = ngay;
                var thongke = await _dbHandler.ThongKeTongHop(tongHopDate);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("BenhNhanTheoPhongKham/{ngay}")]
        public async Task<ActionResult<List<ThongKeNgoaiTru>>> BenhNhanTheoPhongKham(string ngay)
        {
            try
            {
                var benhnhantheoPK = ngay;
                var thongke = await _dbHandler.BenhNhanTheoPK(benhnhantheoPK);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("ICD/{ngay}")]
         public async Task<ActionResult<List<ICD>>> ICD(string ngay)
         {
            try
            {
                var ICD = ngay;
                var thongke = await _dbHandler.ICD(ICD);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
         }

        [HttpGet("ToaNhieuNhat/{ngay}")]
        public async Task<ActionResult<List<ToaNhieuNhat>>> ToaNhieuNhat(string ngay)
        {
            try
            {
                var ToaNhieuNhat = ngay;
                var thongke = await _dbHandler.ToaNhieuNhat(ToaNhieuNhat);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("SoLuotKeBH/{ngay}")]
        public async Task<ActionResult<List<LuotKe>>> SoLuotKeBH(string ngay)
        {
            try
            {
                var SoLuotKeBH = ngay;
                var thongke = await _dbHandler.LuotKeBH(SoLuotKeBH);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("ThuocKeBH/{ngay}")]
        public async Task<ActionResult<List<LuotKe>>> ThuocKeBH(string ngay)
        {
            try
            {
                var ThuocKeBH = ngay;
                var thongke = await _dbHandler.ThuocKeBH(ThuocKeBH);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("SoLuotKeTP/{ngay}")]
        public async Task<ActionResult<List<LuotKe>>> SoLuotKeTP(string ngay)
        {
            try
            {
                var SoLuotKeTP = ngay;
                var thongke = await _dbHandler.LuotKeTP(SoLuotKeTP);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("ThuocKeTP/{ngay}")]
        public async Task<ActionResult<List<LuotKe>>> ThuocKeTP(string ngay)
        {
            try
            {
                var ThuocKeTP = ngay;
                var thongke = await _dbHandler.ThuocKeTP(ThuocKeTP);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("TrenNamMon/{ngay}")]
        public async Task<ActionResult<List<LuotKe>>> TrenNamMon(string ngay)
        {
            try
            {
                var TrenNamMon = ngay;
                var thongke = await _dbHandler.TrenNamMonThuoc(TrenNamMon);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("TongTienCaoNhat/{ngay}")]
        public async Task<ActionResult<List<LuotKe>>> TongTienCaoNhat(string ngay)
        {
            try
            {
                var TongTienCaoNhat = ngay;
                var thongke = await _dbHandler.TongTienCaoNhat(TongTienCaoNhat);

                return Ok(thongke);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("ToaThuoc/{idToaThuoc}")]
        public async Task<ActionResult<List<ToaThuoc>>> GetToaThuoc(int idToaThuoc)
        {
            try
            {
                var IDToaThuoc = idToaThuoc;
                var result = await _dbHandler.LayToaThuoc(idToaThuoc);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpGet("wcfToaThuoc/{ID_ky}")]
        public async Task<IActionResult> GetToaThuocFile(string ID_Ky)
        {

            wcfToaThuocKySo.Service1Client sv = new wcfToaThuocKySo.Service1Client();
            var se = await sv.fLayFileDaKyAsync(ID_Ky);
            return File(se.fLayFileDaKyResult, "application/pdf");              
        }

        [HttpGet("wcfToaThuocChuaKy/MaHoSo={MaHoSo}&IDHOSOKHAMBENH={IDHOSOKHAMBENH}&IDTOATHUOC={IDTOATHUOC}")]
        public async Task<IActionResult> GetToaThuocFileChuaKy(string MaHoSo, int IDHOSOKHAMBENH, int IDTOATHUOC)
        {
            wcfToaThuoc.Service1Client sv = new wcfToaThuoc.Service1Client();
            var se = await sv.fGetToaThuocBVAsync(MaHoSo, IDHOSOKHAMBENH, IDTOATHUOC);
            return File(se, "application/pdf");
        }

        [HttpGet("DanhSachPK")]
        public async Task<IActionResult> DanhSachPK()
        {
            try
            {
                var ds = await _dbHandler.DanhSachPKAsync();
                return Ok(new
                {
                    success = true,
                    data = ds
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Lỗi khi lấy danh sách phòng khám.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Lấy danh sách bác sĩ toa thuốc theo ngày và phòng khám
        /// GET: api/ThongKeBenhVien/BacSiToaThuoc?tuNgay=2025-10-01&denNgay=2025-10-10&IDPhongKham=2
        /// </summary>
        [HttpGet("BacSiToaThuoc")]
        public IActionResult BacSiToaThuoc(DateTime tuNgay, DateTime denNgay, int IDPhongKham)
        {
            try
            {
                var data = _dbHandler.BacSiToaThuoc(tuNgay, denNgay, IDPhongKham);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("ToaThuoc")]
        public IActionResult GetBacSiToaThuoc([FromQuery] DateTime tuNgay, [FromQuery] DateTime denNgay)
        {
            try
            {
                var result = _dbHandler.BacSiToaThuoc_TatCaPhongKham(tuNgay, denNgay);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy dữ liệu", detail = ex.Message });
            }
        }

        [HttpGet("ToaThuocChiTiet")]
        public IActionResult GetToaThuocChiTiet([FromQuery] DateTime tuNgay, [FromQuery] DateTime denNgay)
        {
            try
            {
                var result = _dbHandler.ToaThuocChiTiet(tuNgay, denNgay);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy dữ liệu", detail = ex.Message });
            }
        }

        [HttpGet("ExportBacSiToaThuocExcel")]
        public IActionResult ExportBacSiToaThuocExcel(DateTime tuNgay, DateTime denNgay, int? IDPhongKham)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var data = _dbHandler.BacSiToaThuoc(tuNgay, denNgay, IDPhongKham);

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("ThongKeToaThuoc");

                ws.Cells["A1"].Value = "BÁO CÁO THỐNG KÊ TOA THUỐC";
                ws.Cells["A1:E1"].Merge = true;
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 16;
                ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                ws.Cells["A3"].Value = "Từ ngày:";
                ws.Cells["B3"].Value = tuNgay.ToString("dd/MM/yyyy");
                ws.Cells["C3"].Value = "Đến ngày:";
                ws.Cells["D3"].Value = denNgay.ToString("dd/MM/yyyy");

                string[] headers = { "STT", "Mã bác sĩ", "Tên bác sĩ", "Phòng khám", "Số lượng toa thuốc" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[5, i + 1].Value = headers[i];
                    ws.Cells[5, i + 1].Style.Font.Bold = true;
                    ws.Cells[5, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells[5, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                int row = 6;
                int stt = 1;
                foreach (var item in data.DanhSach)
                {
                    ws.Cells[row, 1].Value = stt++;
                    ws.Cells[row, 2].Value = item.MaBacSi;
                    ws.Cells[row, 3].Value = item.TenBacSi;
                    ws.Cells[row, 4].Value = item.TenPhongKham;
                    ws.Cells[row, 5].Value = item.SoLuongToaThuoc;
                    row++;
                }

                ws.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"ThongKeToaThuoc_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
    }
}
