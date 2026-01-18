using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QuotationProject.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace QuotationProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public IWebHostEnvironment _env { get; set; }
        public HomeController(IWebHostEnvironment env, ILogger<HomeController> logger)
        {
            _logger = logger;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var username = User.Identity?.Name ?? "Anonymous";
            var claims = new List<Claim>
                    {
                       // new Claim(ClaimTypes.NameIdentifier, username),
                        new Claim(ClaimTypes.Name, username),
                        //new Claim(ClaimTypes.Email, username.ToLower() + "@youremail.com"),
                        //new Claim(ClaimTypes.Role, "Users"),
                        //new Claim("원하는 이름", "원하는 값")
                    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            //await HttpContext.SignInAsync(
            // CookieAuthenticationDefaults.AuthenticationScheme,
            // claimsPrincipal,
            // new AuthenticationProperties
            // {
            //     IsPersistent = true, // 브라우저 닫아도 유지 여부
            //     ExpiresUtc = DateTime.UtcNow.AddDays(7) // 쿠키 만료 시간 설정
            // });


            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile upload)
        {
            if (upload == null || upload.Length == 0)
            {
                return Json(new { uploaded = 0, error = new { message = "No file uploaded." } });
            }

            var fileName = Path.GetFileName(upload.FileName);
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads"); // Create an 'uploads' folder in wwwroot

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await upload.CopyToAsync(stream);
            }

            var fileUrl = $"/uploads/{fileName}"; // URL to access the uploaded image

            return Json(new { uploaded = 1, fileName = fileName, url = fileUrl });
        }

        public IActionResult UploadImage(List<IFormFile> files)
        {

            var filepath = "";

            foreach (IFormFile photo in Request.Form.Files)
            {
                string serverMapPath = Path.Combine(_env.WebRootPath, "uploads", photo.FileName);
                // var serverMapPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", photo.Name);
                using (var stream = new FileStream(serverMapPath, FileMode.Create))
                {
                    photo.CopyTo(stream);
                }
                filepath = "https://" + HttpContext.Request.Host.Value + "/Images/" + photo.FileName;
            }


            return Json(new { url = filepath });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
