using Microsoft.AspNetCore.Mvc;

namespace QuotationProject.Controllers
{
    public class SignController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public SignController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        [HttpPost]
        public IActionResult SaveSignature(string base64Image)
        {
            if (string.IsNullOrEmpty(base64Image))
            {
                return BadRequest("서명 데이터가 없습니다.");
            }

            try
            {
                // 1. 데이터 전처리: "data:image/png;base64," 접두사 제거
                // 클라이언트에서 toDataURL()로 보내면 앞부분에 메타데이터가 붙어옵니다.
                var signatureData = base64Image.Split(',')[1];

                // 2. Base64 문자열을 바이트 배열로 변환
                byte[] bytes = Convert.FromBase64String(signatureData);

                // 3. 저장 경로 설정 (wwwroot/signatures 폴더)
                string webRootPath = _environment.WebRootPath;
                string fileName = $"signature_{DateTime.Now:yyyyMMddHHmmss}.png";
                string filePath = Path.Combine(webRootPath, "signatures", fileName);

                // 폴더가 없으면 생성
                string? directoryPath = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // 4. 파일 쓰기
                System.IO.File.WriteAllBytes(filePath, bytes);

                return Content($"저장 완료! 파일명: {fileName}");
            }
            catch (Exception ex)
            {
                // 에러 로깅
                return StatusCode(500, ex.Message);
            }
        }
    }
}
