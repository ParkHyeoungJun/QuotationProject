using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using QuotationProject.Data;
using QuotationProject.Utils.Context;
using QuotationProject.Utils.IRepository;
using QuotationProject.Utils.Repository;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace QuotationProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();

            #region 한글깨짐 설정
            builder.Services.Configure<WebEncoderOptions>(options =>
               {
                   options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
               }); 
            #endregion


            #region 의존성 주입 
            builder.Services.AddDbContext<QuotationDbContext>(options =>
                 options.UseSqlServer(connectionString));

            builder.Services.AddTransient<IQuotationRepository, QuotationRepository>();
            builder.Services.AddTransient<IQuotationItemRepository, QuotationItemRepository>();

            builder.Services.AddDbContext<ScheduleDbContext>(options =>
                 options.UseSqlServer(connectionString));

            builder.Services.AddTransient<IScheduleRepository, ScheduleRepository>();
            builder.Services.AddTransient<IHolidayRepository, HolidayRepository>();
            builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            #endregion


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
