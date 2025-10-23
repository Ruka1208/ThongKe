using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ThongKe.Models;

namespace ThongKe
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var connectionKhamBenh = Configuration.GetConnectionString("Connection_KhamBenh");
            var connectionNoiTru = Configuration.GetConnectionString("Connection_NoiTru");
            var connectionLogin = Configuration.GetConnectionString("Connection_Login");
            var connectionYCU = Configuration.GetConnectionString("Connection_YCU");
            var SQL_ThongKeBenhVien = Configuration.GetConnectionString("SQL_ThongKeBenhVien");

            services.AddScoped<dbHandler>(provider =>
            {
                return new dbHandler(connectionKhamBenh, connectionNoiTru , connectionLogin , connectionYCU,SQL_ThongKeBenhVien);
            });

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Login";
            });

            services.AddControllersWithViews();

            services.AddSession();

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "BangDienNhaThuoc";
                options.ExpireTimeSpan = TimeSpan.FromDays(60);
                options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
                options.SlidingExpiration = true;
            });


            services.AddAntiforgery(options =>
            {
                options.FormFieldName = "CSRF";
                options.HeaderName = "CSRFHeader";
                options.Cookie.Name = "CSRFCookie";
            });
            services.AddDistributedMemoryCache();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder => builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors("AllowAll");

            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllers();
            });
        }
    }
}
