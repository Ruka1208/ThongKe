using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Data.SqlClient;
using System;
using System.Reflection.Metadata;

namespace ThongKe.Models
{
    public class ReportDBHandel
    {
        public readonly string Connection_KhamBenh;
        public readonly string Connection_NoiTru;
        public readonly string Connection_Login;
        public readonly string Connection_YCU;

        public ReportDBHandel(string connectionKhamBenh, string connectionNoiTru, string connection_Login, string connection_YCU)
        {
            Connection_KhamBenh = connectionKhamBenh;
            Connection_NoiTru = connectionNoiTru;
            Connection_Login = connection_Login;
            Connection_YCU = connection_YCU;
        }

    }
}
