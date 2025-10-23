using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using System.Linq;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using Rest;
using RestSharp;

namespace ThongKe.Models
{
    public class dbHandler
    {
        public readonly string Connection_KhamBenh;
        public readonly string Connection_NoiTru;
        public readonly string Connection_Login;
        public readonly string Connection_YCU;
        public readonly string SQL_ThongKeBenhVien;
        private string securekey = "chinmuoitambamothaiba";
        private string errorMessage = "";
        public dbHandler(string connectionKhamBenh, string connectionNoiTru , string connection_Login , string connection_YCU, string sql_ThongKeBenhVien)
        {
            Connection_KhamBenh = connectionKhamBenh;
            Connection_NoiTru = connectionNoiTru;
            Connection_Login = connection_Login;
            Connection_YCU = connection_YCU;
            SQL_ThongKeBenhVien = sql_ThongKeBenhVien;
        }

        //Đăng Nhập

        public NhanVien DangNhap(NhanVien nhanvien)
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(Connection_Login);
            try
            {
                con.Open();
                string query = "select HoLot + ' '+ Ten as HoTen, MatMaMaHoa, MaNhanVien From tbl_NhanVien" +
                    " Where MaNhanVien = @MaNhanVien and MatMaMaHoa = @MatMaMaHoa";

                SqlCommand com = new SqlCommand(query, con);
                com.Parameters.AddWithValue("@MaNhanVien", nhanvien.MaNhanVien);
                com.Parameters.AddWithValue("@MatMaMaHoa", nhanvien.MatMaMaHoa);
                com.CommandType = CommandType.Text;

                SqlDataAdapter da = new SqlDataAdapter(com);
                da.Fill(dt);
                con.Close();
                if (dt.Rows.Count < 1) return null;
                return new NhanVien()
                {
                    HoTen = dt.Rows[0]["HoTen"].ToString(),
                    MaNhanVien = dt.Rows[0]["MaNhanVien"].ToString(),
                    MatMaMaHoa = dt.Rows[0]["MatMaMaHoa"].ToString()
                };

            }
            catch (Exception e)
            {
                con.Close();
                errorMessage = e.Message;
                return null;
            }

        }

        public NhanVien DBLogin(AuthRequest user)
        {
            string MaHoaPass = Rijndael.EncryptString(user.MatKhau, securekey);
            NhanVien nhanvien = new NhanVien() { MaNhanVien = user.MaNhanVien, MatMaMaHoa = MaHoaPass };
            var result = DangNhap(nhanvien);
            return result;
        }


        //NGOẠI TRÚ

        public async Task<List<ThongKeNgoaiTru>> ThongKeTongHop(string NgayKham)
        {
            List<ThongKeNgoaiTru> thongKeNgoaiTru = new List<ThongKeNgoaiTru>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website_NgoaiTru_Chung @Ngay";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham; 
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[0];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        string tenthongke = row["TenThongKe"].ToString();
                        string giaitri = row["GiaTri"].ToString();
                        double phantram = Convert.ToDouble(row["PhanTram"]);
                        int hienthiphantram = Convert.ToInt32(row["HienThiPhanTram"]);
                        thongKeNgoaiTru.Add(new ThongKeNgoaiTru
                        {
                            TenThongKe = tenthongke,
                            GiaTri = giaitri,
                            PhanTram = phantram,
                            HienThiPhanTram = hienthiphantram
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<BenhNhanTheoPK>> BenhNhanTheoPK(string NgayKham)
        {
            List<BenhNhanTheoPK> thongKeNgoaiTru = new List<BenhNhanTheoPK>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_KhamBenh))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_VBD_PhanBobenhNhanTheoPhongKham @Ngay";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham; // Chỉnh sửa từ SqlDbType.DateTime thành SqlDbType.VarChar
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[0];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluong = Convert.ToInt32(row["SoLuong"]);
                        int tongdangky = Convert.ToInt32(row["TongDangKy"]);
                        string tenphongkham = row["TENPHONGKHAM"].ToString();
                        thongKeNgoaiTru.Add(new BenhNhanTheoPK
                        {
                            TENPHONGKHAM = tenphongkham,
                            SoLuong = soluong,
                            TongDangKy = tongdangky
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<ICD>> ICD(string NgayKham)
        {
            List<ICD> thongKeNgoaiTru = new List<ICD>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham; // Chỉnh sửa từ SqlDbType.DateTime thành SqlDbType.VarChar
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[9];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluong = Convert.ToInt32(row["SoLuong"]);
                        string maicd10 = row["MAICD10"].ToString();
                        string vviet = row["VVIET"].ToString();
                        thongKeNgoaiTru.Add(new ICD
                        {
                            SoLuong = soluong,
                            MAICD10 = maicd10,
                            VVIET = vviet
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<LuotKe>> LuotKeBH(string NgayKham)
        {
            List<LuotKe> thongKeNgoaiTru = new List<LuotKe>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[7];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluotke = Convert.ToInt32(row["SoLuotKe"]);
                        string tenthuoc = row["TenThuoc"].ToString();
                        double tyle = Convert.ToDouble(row["TyLe"]);
                        thongKeNgoaiTru.Add(new LuotKe
                        {
                            SoLuotKe = soluotke,
                            TenThuoc = tenthuoc,
                            TyLe = tyle
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<LuotKe>> LuotKeTP(string NgayKham)
        {
            List<LuotKe> thongKeNgoaiTru = new List<LuotKe>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[5];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluotke = Convert.ToInt32(row["SoLuotKe"]);
                        string tenthuoc = row["TenThuoc"].ToString();
                        double tyle = Convert.ToDouble(row["TyLe"]);
                        thongKeNgoaiTru.Add(new LuotKe
                        {
                            SoLuotKe = soluotke,
                            TenThuoc = tenthuoc,
                            TyLe = tyle
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<ThuocKe>> ThuocKeBH(string NgayKham)
        {
            List<ThuocKe> thongKeNgoaiTru = new List<ThuocKe>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[6];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        string tenthuoc = row["TenThuoc"].ToString();
                        double soluongke = Convert.ToDouble(row["SoLuongKe"]);
                        thongKeNgoaiTru.Add(new ThuocKe
                        {
                            SoLuongKe = soluongke,
                            TenThuoc = tenthuoc,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<ThuocKe>> ThuocKeTP(string NgayKham)
        {
            List<ThuocKe> thongKeNgoaiTru = new List<ThuocKe>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[4];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        string tenthuoc = row["TenThuoc"].ToString();
                        double soluongke = Convert.ToDouble(row["SoLuongKe"]);
                        thongKeNgoaiTru.Add(new ThuocKe
                        {
                            SoLuongKe = soluongke,
                            TenThuoc = tenthuoc,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }
        
        public async Task<List<ToaNhieuNhat>> ToaNhieuNhat(string NgayKham)
        {
            List<ToaNhieuNhat> thongKeNgoaiTru = new List<ToaNhieuNhat>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham; // Chỉnh sửa từ SqlDbType.DateTime thành SqlDbType.VarChar
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[8];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluongtoa = Convert.ToInt32(row["SoLuongToa"]);
                        string hotennguoidung = row["HoTenNguoiDung"].ToString();
                        int tongtoatp = Convert.ToInt32(row["TongToaTP"]);
                        int tongtoabhyt = Convert.ToInt32(row["TongToaBHYT"]);
                        thongKeNgoaiTru.Add(new ToaNhieuNhat
                        {
                            SoLuongToa = soluongtoa,
                            HoTenNguoiDung = hotennguoidung,
                            TongToaTP = tongtoatp,
                            TongToaBHYT = tongtoabhyt,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<TongTienCaoNhat>> TongTienCaoNhat(string NgayKham)
        {
            List<TongTienCaoNhat> thongKeNgoaiTru = new List<TongTienCaoNhat>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham; // Chỉnh sửa từ SqlDbType.DateTime thành SqlDbType.VarChar
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[3];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        double tongtien = Convert.ToDouble(row["TongTien"]);
                        string hotenbenhnhan = row["HoTenBenhNhan"].ToString();
                        string hotenbacsi = row["HoTenBacSi"].ToString();
                        int idtoathuoc = Convert.ToInt32(row["IDTOATHUOC"]);
                        thongKeNgoaiTru.Add(new TongTienCaoNhat
                        {
                            TongTien = tongtien,
                            HoTenBenhNhan = hotenbenhnhan,
                            HoTenBacSi = hotenbacsi,
                            IDTOATHUOC = idtoathuoc
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<TrenNamMonThuoc>> TrenNamMonThuoc(string NgayKham)
        {
            List<TrenNamMonThuoc> thongKeNgoaiTru = new List<TrenNamMonThuoc>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham; // Chỉnh sửa từ SqlDbType.DateTime thành SqlDbType.VarChar
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = false;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[2];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluong = Convert.ToInt32(row["soluong"]);
                        string hotenbenhnhan = row["HoTenBenhNhan"].ToString();
                        string hotenbacsi = row["HoTenBacSi"].ToString();
                        int idtoathuoc = Convert.ToInt32(row["IDTOATHUOC"]);

                        thongKeNgoaiTru.Add(new TrenNamMonThuoc
                        {
                            SoLuong = soluong,
                            HoTenBenhNhan = hotenbenhnhan,
                            HoTenBacSi = hotenbacsi,
                            IDTOATHUOC = idtoathuoc
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<ToaThuoc>> LayToaThuoc(int idToaThuoc)
        {
            List<ToaThuoc> toathuoc = new List<ToaThuoc>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection_KhamBenh))
                {
                    await connection.OpenAsync();
                    string query = @"select b.MaHoSo , a.IDLuuTruKySo , a.IDHOSOKHAMBENH , a.IDTOATHUOC from KB_tbd_ToaThuoc a
                                    inner join KB_tbd_HoSoKhamBenh b ON a.IDHOSOKHAMBENH = b.IDHoSoKhamBenh 
                                    where IDTOATHUOC = @IDTOATHUOC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@IDTOATHUOC", SqlDbType.Int).Value = idToaThuoc;

                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            await Task.Run(() => da.Fill(dt));

                            foreach (DataRow row in dt.Rows)
                            {
                                string idluutrukyso = row["IDLuuTruKySo"].ToString();
                                string maHoSo = row["MaHoSo"].ToString();
                                int idHoSoKhamBenh = Convert.ToInt32(row["IDHOSOKHAMBENH"]);
                                int idtoathuoc = Convert.ToInt32(row["IDTOATHUOC"]);
                                toathuoc.Add(new ToaThuoc
                                {
                                    IDLuuTruKySo = idluutrukyso,
                                    IDHOSOKHAMBENH = idHoSoKhamBenh,
                                    MaHoSo = maHoSo,
                                    IDTOATHUOC = idtoathuoc
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return toathuoc;
        }



        //NỘI TRÚ

        public async Task<List<BenhNhanDieuTheoTaiKhoa>> BNDieuTriTheoKhoa(string NgayKham)
        {
            List<BenhNhanDieuTheoTaiKhoa> thongKeNgoaiTru = new List<BenhNhanDieuTheoTaiKhoa>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_KhamBenh))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_VBD_BenhNhanDangDieuTriTheoKhoa @Ngay";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[0];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluong = Convert.ToInt32(row["SoLuong"]);
                        string tenkhoaphong = row["TenKhoaPhong"].ToString();


                        thongKeNgoaiTru.Add(new BenhNhanDieuTheoTaiKhoa
                        {
                            SoLuong = soluong,
                            TenKhoaPhong = tenkhoaphong,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<ThongKeNoiTru>> ThongKeNoiTru(string NgayKham)
        {
            List<ThongKeNoiTru> thongKeNgoaiTru = new List<ThongKeNoiTru>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_ThongKe_Website @Ngay,@IsNoiTru";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        command.Parameters.Add("IsNoiTru", SqlDbType.Bit).Value = true;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[0];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int giatri = Convert.ToInt32(row["GiaTri"]);
                        string tenthongke = row["TenThongKe"].ToString();
                      
                        thongKeNgoaiTru.Add(new ThongKeNoiTru
                        {
                            GiaTri = giatri,
                            TenThongKe = tenthongke,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        public async Task<List<BieuDoCaMo>> SoCaMo(string NgayKham , string DenNgay)
        {
            List<BieuDoCaMo> thongKeNgoaiTru = new List<BieuDoCaMo>();

            try
            {
                DataSet ds = new DataSet();
                using (SqlConnection connection = new SqlConnection(Connection_NoiTru))
                {
                    await connection.OpenAsync();
                    string query = @"exec sp_BieuDo_SoCaMo @Ngay,@DenNgay";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Ngay", SqlDbType.VarChar).Value = NgayKham;
                        command.Parameters.Add("@DenNgay", SqlDbType.VarChar).Value = DenNgay;
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => da.Fill(ds));
                        }
                    }
                }

                DataTable dataTable1 = ds.Tables[0];
                if (dataTable1.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable1.Rows)
                    {
                        int soluong1 = Convert.ToInt32(row["SoLuong1"]);
                        int soluong2 = Convert.ToInt32(row["SoLuong2"]);
                        int soluong3 = Convert.ToInt32(row["SoLuong3"]);
                        string chedophauthuat = row["CheDoPhauThuat"].ToString();
                        DateTime thu = Convert.ToDateTime(row["t"]);

                        thongKeNgoaiTru.Add(new BieuDoCaMo
                        {
                            SoLuong1 = soluong1,
                            SoLuong2 = soluong2,
                            SoLuong3 = soluong3,
                            CheDoPhauThuat = chedophauthuat,
                            t = thu,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return thongKeNgoaiTru;
        }

        //Y Cụ Tồn Connection_YCU

        public List<BSPT> LayDSBSPT(string group)
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(Connection_YCU);
            try
            {

                con.Open();
                string query = "sp_CapNhat_BacSiPhauThuat 1";
                if (group == "1")
                {
                    query = "sp_CapNhat_BacSiPhauThuat 0";
                }

                SqlCommand com = new SqlCommand(query, con)
                {
                    CommandType = CommandType.Text

                };
                SqlDataAdapter da = new SqlDataAdapter(com);
                da.Fill(dt);
                con.Close();

                var convertedList = (from rw in dt.AsEnumerable()
                                     select new BSPT()
                                     {
                                         Nam = Convert.ToString(rw["Nam"]),
                                         Thang = Convert.ToString(rw["Thang"]),
                                         MaBacSiPhauThuat = Convert.ToString(rw["MaBacSiPhauThuat"]),
                                         HoTen = Convert.ToString(rw["HoTen"]),
                                         TenNhomThongKe = Convert.ToString(rw["TenNhomThongKe"]),
                                         MaYDungCu = Convert.ToString(rw["MaYDungCu"]),
                                         TenYDungcu = Convert.ToString(rw["TenYDungcu"]),
                                         TenHangSX = Convert.ToString(rw["TenHangSX"]),
                                         SoLuong = Convert.ToDecimal(rw["SoLuong"]).ToString("G29"),
                                         DonGia = Convert.ToDecimal(rw["DonGia"]).ToString("G29"),
                                         TongTien = Convert.ToDecimal(rw["TongTien"]).ToString("G29")
                                     }).ToList();

                return convertedList;

            }
            catch
            {
                con.Close();
                return null;
            }
        }

        public List<YCTON> LayDSYCTon(string group)
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(Connection_YCU);
            try
            {

                con.Open();
                string query = "sp_DanhSachYDungCu_Ton 1";
                if (group == "1")
                {
                    query = "sp_DanhSachYDungCu_Ton 0";
                }

                SqlCommand com = new SqlCommand(query, con)
                {
                    CommandType = CommandType.Text

                };
                SqlDataAdapter da = new SqlDataAdapter(com);
                da.Fill(dt);
                con.Close();

                var convertedList = (from rw in dt.AsEnumerable()
                                     select new YCTON()
                                     {
                                         MaThuoc = Convert.ToString(rw["MaThuoc"]),
                                         TenThuoc = Convert.ToString(rw["TenThuoc"]),
                                         SL = Convert.ToDecimal(rw["SoLuong"]).ToString("G29"),
                                         SLT = Convert.ToDecimal(rw["SoLuongton_yc"]).ToString("G29"),
                                         PhanTramTonYC = Convert.ToDecimal(rw["SoLuongton_yc"]) == 0 ? "0%" 
                                         : (Convert.ToDecimal(rw["SoLuongton_yc"]) / Convert.ToDecimal(rw["SoLuong"])).ToString("0.00%"),
                                         DonGia = Convert.ToDecimal(rw["dongia"]).ToString("G29"),
                                         TenHSX = Convert.ToString(rw["TenHangSX"]),
                                         NhaThau = Convert.ToString(rw["NhaThau"])
                                     }).ToList();

                return convertedList;


            }
            catch
            {
                con.Close();
                return null;
            }
        }

        public List<SDYC> LayDSYCBS(string code)
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(Connection_YCU);
            try
            {
                con.Open();
                string query = "sp_ChiTietSuDungYDungCu";

                SqlCommand com = new SqlCommand(query, con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                com.Parameters.Add("@MayDungCu", SqlDbType.NVarChar);
                com.Parameters["@MayDungCu"].Value = code;

                SqlDataAdapter da = new SqlDataAdapter(com);
                da.Fill(dt);
                con.Close();

                var convertedList = (from rw in dt.AsEnumerable()
                                     select new SDYC()
                                     {
                                         MaBacSiPhauThuat = Convert.ToString(rw["MaBacSiPhauThuat"]),
                                         HoTenNguoiDung = Convert.ToString(rw["HoTenNguoiDung"]),
                                         SoLuong = Convert.ToString(rw["SoLuong"]),
                                         NgayVienPhi = Convert.ToString(rw["NgayVienPhi"])
                                     }).ToList();

                return convertedList;

            }
            catch
            {
                con.Close();
                return null;
            }
        }

        public async Task<List<DanhSachPK>> DanhSachPKAsync()
        {
            var danhSachPK = new List<DanhSachPK>();

            try
            {
                using (var con = new SqlConnection(SQL_ThongKeBenhVien))
                {
                    await con.OpenAsync();

                    string query = @"
                        SELECT IDPhongKham, TENPHONGKHAM  
                        FROM kvs_KhamBenh.dbo.KB_tbl_PhongKham 
                        WHERE PhongKham = 1 
                            AND HIENTHI = 1 
                            AND NhapVienTaiPhongKham = 1 
                            AND SuDungGoiSoThuTu = 1";

                    using (var command = new SqlCommand(query, con))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            danhSachPK.Add(new DanhSachPK
                            {
                                IDPhongKham = reader.GetInt32(0),
                                TENPHONGKHAM = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy danh sách phòng khám: " + ex.Message);
                throw;
            }

            return danhSachPK;
        }

        public TongCoKhongToaThuoc BacSiToaThuoc(DateTime TuNgay, DateTime DenNgay, int? IDPhongKham)
        {
            var result = new TongCoKhongToaThuoc
            {
                DanhSach = new List<BacSiToaThuoc>(),
                TongCoToaThuoc = 0,
                TongKhongCoToaThuoc = 0
            };

            using (SqlConnection con = new SqlConnection(SQL_ThongKeBenhVien))
            {
                try
                {
                    using (SqlCommand com = new SqlCommand("sp_BacSi_ToaThuoc", con))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@TuNgay", TuNgay);
                        com.Parameters.AddWithValue("@DenNgay", DenNgay);
                        com.Parameters.AddWithValue("@IDPhongKham", IDPhongKham ?? 0);

                        using (SqlDataAdapter da = new SqlDataAdapter(com))
                        {
                            DataSet ds = new DataSet();
                            da.Fill(ds);

                            // Bảng 1: danh sách chi tiết bác sĩ - toa thuốc
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                result.DanhSach = (from rw in ds.Tables[0].AsEnumerable()
                                                   select new BacSiToaThuoc
                                                   {
                                                       NgayKham = rw.Field<DateTime>("NgayKham"),
                                                       MaBacSi = rw.Field<string>("MaBacSi"),
                                                       TenBacSi = rw.Field<string>("TenBacSi"),
                                                       TenPhongKham = rw.Field<string>("TenPhongKham"),
                                                       SoLuongToaThuoc = rw.Field<int>("SoLuongToaThuoc")
                                                   }).ToList();
                            }

                            // Bảng 2: tổng cộng
                            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                            {
                                DataRow tongRow = ds.Tables[1].Rows[0];
                                result.TongCoToaThuoc = Convert.ToInt32(tongRow["TongCoToaThuoc"]);
                                result.TongKhongCoToaThuoc = Convert.ToInt32(tongRow["TongKhongCoToaThuoc"]);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi lấy dữ liệu BacSiToaThuoc: " + ex.Message);
                }
            }

            return result;
        }
        public List<TongCoKhongToaThuoc> BacSiToaThuoc_TatCaPhongKham(DateTime TuNgay, DateTime DenNgay)
        {
            var result = new List<TongCoKhongToaThuoc>();

            using (SqlConnection con = new SqlConnection(SQL_ThongKeBenhVien))
            {
                using (SqlCommand com = new SqlCommand("sp_BacSi_ToaThuoc", con))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@TuNgay", TuNgay);
                    com.Parameters.AddWithValue("@DenNgay", DenNgay);
                    com.Parameters.AddWithValue("@IDPhongKham", 0); // lấy tất cả phòng khám

                    using (SqlDataAdapter da = new SqlDataAdapter(com))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        // ✅ Kiểm tra có dữ liệu không
                        if (ds.Tables.Count >= 3 && ds.Tables[1].Rows.Count > 0 && ds.Tables[2].Rows.Count > 0)
                        {
                            // 🔹 Bảng 1: Danh sách chi tiết bác sĩ - toa thuốc
                            var danhSach = (from rw in ds.Tables[1].AsEnumerable()
                                            select new BacSiToaThuoc
                                            {
                                                NgayKham = rw.Field<DateTime>("NgayKham"),
                                                MaBacSi = rw.Field<string>("MaBacSi"),
                                                TenBacSi = rw.Field<string>("TenBacSi"),
                                                TenPhongKham = rw.Field<string>("TenPhongKham"),
                                                SoLuongToaThuoc = rw.Field<int>("SoLuongToaThuoc")
                                            }).ToList();

                            // 🔹 Bảng 2: Tổng hợp theo phòng khám
                            var tongHop = (from rw in ds.Tables[2].AsEnumerable()
                                           select new
                                           {
                                               TenPhongKham = rw.Field<string>("TenPhongKham"),
                                               TongCoToaThuoc = rw.Field<int>("TongCoToaThuoc"),
                                               TongKhongCoToaThuoc = rw.Field<int>("TongKhongCoToaThuoc")
                                           }).ToList();

                            // 🔹 Ghép hai bảng lại theo tên phòng khám
                            var nhomTheoPhongKham = tongHop.Select(t => new TongCoKhongToaThuoc
                            {
                                TenPhongKham = t.TenPhongKham,
                                TongCoToaThuoc = t.TongCoToaThuoc,
                                TongKhongCoToaThuoc = t.TongKhongCoToaThuoc,
                                DanhSach = danhSach
                                    .Where(x => x.TenPhongKham == t.TenPhongKham)
                                    .OrderByDescending(x => x.SoLuongToaThuoc)
                                    .ToList()
                            }).ToList();

                            result = nhomTheoPhongKham;
                        }
                    }
                }
            }

            return result;
        }

        public List<ToaThuocChiTiet> ToaThuocChiTiet(DateTime TuNgay, DateTime DenNgay)
        {
            List<ToaThuocChiTiet> danhSach = new List<ToaThuocChiTiet>();

            try
            {
                using (SqlConnection con = new SqlConnection(SQL_ThongKeBenhVien))
                {
                    using (SqlCommand com = new SqlCommand("sp_BacSi_ToaThuoc", con))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@TuNgay", TuNgay);
                        com.Parameters.AddWithValue("@DenNgay", DenNgay);
                        com.Parameters.AddWithValue("@IDPhongKham", 0);

                        using (SqlDataAdapter da = new SqlDataAdapter(com))
                        {
                            DataSet ds = new DataSet();
                            da.Fill(ds);

                            // ✅ Lấy bảng thứ 4 (index 3)
                            if (ds.Tables.Count > 3)
                            {
                                foreach (DataRow row in ds.Tables[3].Rows)
                                {
                                    ToaThuocChiTiet item = new ToaThuocChiTiet
                                    {
                                        IDHoSoKhamBenh = Convert.ToInt32(row["IDHoSoKhamBenh"]),
                                        MaHoSo = row["MaHoSo"].ToString(),
                                        NgayKham = Convert.ToDateTime(row["NgayKham"]),
                                        TenPhongKham = row["TenPhongKham"].ToString(),
                                        MaDoiTuong = row["MaDoiTuong"].ToString(),
                                        MaTheBHYT = row["MaTheBHYT"].ToString(),
                                        IDToaThuoc = row["IDToaThuoc"] == DBNull.Value ? 0 : Convert.ToInt32(row["IDToaThuoc"]),
                                        MaBacSi = row["MaBacSi"].ToString(),
                                        TenBacSi = row["TenBacSi"].ToString(),
                                        IDLuuTruKySo = row["IDLuuTruKySo"] == DBNull.Value ? 0 : Convert.ToInt32(row["IDLuuTruKySo"]),
                                        HOLOT = row["HOLOT"].ToString(),
                                        TEN = row["TEN"].ToString()
                                    };

                                    danhSach.Add(item);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex);
                throw;
            }

            return danhSach;
        }
    }
}
