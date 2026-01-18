using Azure;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Dul.Web;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc;
using QuotationProject.Utils.IRepository;
using QuotationProject.Utils.Models;
using System.Net;
using Path = System.IO.Path;

namespace QuotationProject.Controllers
{
    public class QuotationController : Controller
    {
        private readonly ILogger<QuotationController> _logger;
        private readonly IQuotationRepository _repository;
        private readonly IQuotationItemRepository _quotationItemRepository;
        private readonly IConverter _pdfConverter; // DinkToPdf 서비스
        private readonly IWebHostEnvironment _webHostEnvironment; // 필드 추가
        #region 검색 관련 공통 속성
        // 공통 속성: 검색 모드: 검색 모드이면 true, 그렇지 않으면 false.
        public bool SearchMode { get; set; } = false;
        public string? SearchField { get; set; } // 필드: Name, Title, Content
        public string? SearchQuery { get; set; } // 검색 내용 
        #endregion


        /// <summary>
        /// 현재 보여줄 페이지 번호
        /// </summary>
        public int PageIndex { get; set; } = 0;

        /// <summary>
        /// 총 레코드 갯수(글번호 순서 정렬용)
        /// </summary>
        public int TotalRecordCount { get; set; } = 0;

        public QuotationController(
            ILogger<QuotationController> logger,
            IQuotationRepository repository,
            IQuotationItemRepository quotationItemRepository,
            IConverter pdfConverter,
            IWebHostEnvironment webHostEnvironment) // 생성자 수정
        {
            _logger = logger;
            _repository = repository;
            _quotationItemRepository = quotationItemRepository;
            _pdfConverter = pdfConverter;
            _webHostEnvironment = webHostEnvironment; // 필드 할당
            _logger.LogInformation("QuotationController initialized.");
        }
        public async Task<IActionResult> IndexAsync()
        {
            _logger.LogInformation("게시판 리스트 페이지 로딩");
           
            SearchMode = (
                !string.IsNullOrEmpty(Request.Query["SearchField"]) &&
                !string.IsNullOrEmpty(Request.Query["SearchQuery"])
            );
            if (SearchMode)
            {
                ViewBag.SearchMode = true;
                SearchField = Request.Query["SearchField"].ToString();
                SearchQuery = Request.Query["SearchQuery"].ToString();
            }
            else ViewBag.SearchMode =false;
            //[1] 쿼리스트링에 따른 페이지 보여주기
            if (!string.IsNullOrEmpty(Request.Query["Page"].ToString()))
            {
                // Page는 보여지는 쪽은 1, 2, 3, ... 코드단에서는 0, 1, 2, ...
                PageIndex = Convert.ToInt32(Request.Query["Page"]) - 1;
            }

            if (!SearchMode)
            {
                  //TotalRecordCount = _repository.QuotationsCount;
                //quotations =
              var quotations =  await _repository.PaginatedResultAsync(PageIndex, 10);
                TotalRecordCount = quotations.TotalCount;
                // 주요 정보를 뷰 페이지로 전송
                ViewBag.TotalRecord = TotalRecordCount;
                ViewBag.SearchMode = SearchMode;
                ViewBag.SearchField = SearchField;
                ViewBag.SearchQuery = SearchQuery;
                ViewBag.PageModel = new PagerBase
                {
                    Url = "Quotation/Index",
                    RecordCount = TotalRecordCount,
                    PageSize = 10,
                    PageNumber = PageIndex + 1,
                    SearchMode = SearchMode,
                    SearchField = SearchField,
                    SearchQuery = SearchQuery
                };

                return View(quotations);
            }
            else
            {
                // TotalRecordCount = _repository.GetQuotationsCount(SearchField, SearchQuery);
                var quotations = await _repository.GetQuotationsPagedAsync(PageIndex, 10, SearchField, SearchQuery);
                TotalRecordCount = quotations.TotalCount;
                // 주요 정보를 뷰 페이지로 전송
                ViewBag.TotalRecord = TotalRecordCount;
                ViewBag.SearchMode = SearchMode;
                ViewBag.SearchField = SearchField;
                ViewBag.SearchQuery = SearchQuery;
                ViewBag.PageModel = new PagerBase
                {
                    Url = "Quotation/Index",
                    RecordCount = TotalRecordCount,
                    PageSize = 10,
                    PageNumber = PageIndex + 1,
                    SearchMode = SearchMode,
                    SearchField = SearchField,
                    SearchQuery = SearchQuery
                };

                return View(quotations);
            }
            // 페이저 컨트롤 적용
           
        }

        public async Task<IActionResult> Create()
        {
             Quotation Model = new Quotation();
            Model.Items = new List<QuotationItem>();
            return View(Model);
        }
        [HttpPost]
         
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Quotation quotation)
        {
            await _repository.AddAsync(quotation);                
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(long Id)
        {
            var quotations = await _repository.GetByIdAsync(Id);//_repository.GetAllAsync();
            if (quotations == null) return NotFound();
            return View(quotations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long Id, Quotation quotation)
        {
            var quotations = await _repository.GetByIdAsync(Id);//_repository.GetAllAsync();
            
            
            foreach (var item in quotation.Items)
            {
                item.QuotationId = Id;
                if (item.Id == 0)
                {
                    
                    // 신규 항목 추가
                    await _quotationItemRepository.AddAsync(item);
                }
                else
                {
                    // 기존 항목 수정
                    await _quotationItemRepository.ModfiyAsunc(item);
                }
            }
            await _repository.UpdateAsync(quotation);
            //if (quotations == null) return NotFound();
            return RedirectToAction(nameof(IndexAsync));
        }

        public async Task<IActionResult> Details(long Id)
        {
            var quotations = await _repository.GetByIdAsync(Id);//_repository.GetAllAsync();
            if (quotations == null) return NotFound();
            return View(quotations);
        }

        public async Task<IActionResult> Delete(long Id)
        {            
            await _repository.DeleteAsync(Id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteItem(long itemId)
        {
            await _quotationItemRepository.DeleteAsync(itemId);
            return Ok(new { success = true });
            //return Json(new { success = true, message = "삭제 성공" });
        }

        public async Task<IActionResult> ExportToExcel(int id)
        {
            var quotation = await _repository.GetByIdAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("견적서");

                // --- [스타일 공통 설정] ---
                var headerBackgroundColor = XLColor.FromHtml("#4F81BD"); // 헤더 배경색 (파란색)
                var borderColor = XLColor.LightGray;

                // --- [마스터 정보 레이아웃] ---
                worksheet.Cell("A1").Value = "견적서 상세 정보";
                worksheet.Cell("A1").Style.Font.Bold = true;
                worksheet.Cell("A1").Style.Font.FontSize = 16;
                worksheet.Range("A1:E1").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                worksheet.Cell("A3").Value = "견적번호:";
                worksheet.Cell("B3").Value = quotation.QuoteNumber;
                worksheet.Cell("A4").Value = "고객사명:";
                worksheet.Cell("B4").Value = quotation.ClientName;
                worksheet.Cell("D3").Value = "견적일자:";
                worksheet.Cell("E3").Value = quotation.QuoteDate.ToString("yyyy-MM-dd");
                worksheet.Cell("D4").Value = "총 합계금액:";
                worksheet.Cell("E4").Value = quotation.TotalAmount;
                worksheet.Cell("E4").Style.NumberFormat.Format = "#,##0";
                worksheet.Cell("E4").Style.Font.FontColor = XLColor.Red;
                worksheet.Cell("E4").Style.Font.Bold = true;
                worksheet.Cell("A5").Value = "내용:";
                // worksheet.Cell("B5").Value = quotation.Context ?? string.Empty;
                int currentRow = 5;
                // --- 2. CKEditor 내용 처리 시작 ---
                if (!string.IsNullOrEmpty(quotation.Context))
                {
                    var htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(quotation.Context);
                    // [Step A] 텍스트만 추출하여 셀에 넣기
                    // HTML 태그를 제외한 순수 텍스트 가져오기 & 엔티티(&nbsp; 등) 디코딩
                    string plainText = WebUtility.HtmlDecode(htmlDoc.DocumentNode.InnerText).Trim();
                    // [Step A] 텍스트만 추출하여 셀에 넣기
                    if (!string.IsNullOrEmpty(plainText))
                    {
                        var textCell = worksheet.Cell(currentRow, 2);
                        textCell.Value = plainText;

                        // 스타일: 텍스트 줄바꿈 허용, 위쪽 정렬
                        textCell.Style.Alignment.WrapText = true;
                        textCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                        // 내용 길이에 따라 행 높이 대략적 조절 (글자수 기반 추정)
                        // 100자당 20픽셀 정도로 계산 (필요시 조정)
                        double estimatedHeight = 25 + (plainText.Length / 50.0) * 15;
                        worksheet.Row(currentRow).Height = estimatedHeight > 400 ? 400 : estimatedHeight; // 최대 높이 제한
                        currentRow++; // 텍스트 다음 줄로 이동
                    }
                    // [Step B] 이미지 태그 처리
                    var imgNodes = htmlDoc.DocumentNode.SelectNodes("//img");
                    if (imgNodes != null)
                    {
                        using (var httpClient = new HttpClient())
                        {
                            foreach (var imgNode in imgNodes)
                            {
                                var imgSrc = imgNode.GetAttributeValue("src", "");
                                if (string.IsNullOrEmpty(imgSrc)) continue;

                                try
                                {
                                    // 이미지 데이터 다운로드
                                    byte[] imageBytes = await GetImageBytes(imgSrc, httpClient);
                                    if (imageBytes != null)
                                    {
                                        using (var ms = new MemoryStream(imageBytes))
                                        {
                                            // 이미지를 현재 행(currentRow)에 삽입
                                            var picture = worksheet.AddPicture(ms)
                                                .MoveTo(worksheet.Cell(currentRow, 2)) // B열 현재 행에 배치
                                                .Scale(0.5); // 크기 조절 (0.5 = 50%)
                                            // 필요시 크기 조절
                                            // 행 높이 조절 (이미지 높이에 맞춤)
                                            double imgHeight = picture.Height * 0.5; // 스케일 적용된 높이
                                            worksheet.Row(currentRow).Height = imgHeight > 400 ? 400 : imgHeight; // 최대 높이 제한
                                            currentRow++; // 이미지 다음 줄로 이동
                                        }

                                    }

                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"이미지 로드 실패: {imgSrc}, 오류: {ex.Message}");
                                    // 이미지 로드 실패 시 무시하고 계속 진행
                                }

                            }
                        }
                    }
                }

                currentRow+= 1; // 한 줄 띄우기



                // --- [품목 테이블 헤더 설정] ---

                worksheet.Cell(currentRow, 1).Value = "No";
                worksheet.Cell(currentRow, 2).Value = "품목명";
                worksheet.Cell(currentRow, 3).Value = "단가";
                worksheet.Cell(currentRow, 4).Value = "수량";
                worksheet.Cell(currentRow, 5).Value = "금액";

                // 헤더 스타일 적용
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 5);
                headerRange.Style.Fill.BackgroundColor = headerBackgroundColor;
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // --- [품목 테이블 데이터 추가] ---
                int itemStartRow = currentRow + 1;
                int index = 1;
                foreach (var item in quotation.Items)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = index++;
                    worksheet.Cell(currentRow, 2).Value = item.ProductName;
                    worksheet.Cell(currentRow, 3).Value = item.UnitPrice;
                    worksheet.Cell(currentRow, 4).Value = item.Quantity;
                    worksheet.Cell(currentRow, 5).FormulaA1 = $"C{currentRow}*D{currentRow}"; // 엑셀 수식 적용

                    // 숫자 포맷
                    worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0";
                    worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0";
                }

                // --- [테이블 테두리 및 자동 줄바꿈/너비 설정] ---
                var tableRange = worksheet.Range(6, 1, currentRow, 5);
                tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                tableRange.Style.Border.OutsideBorderColor = borderColor;
                tableRange.Style.Border.InsideBorderColor = borderColor;

                // 열 너비 자동 조절 (AutoFit)
                worksheet.Columns().AdjustToContents();

                // 특정 열 너비 추가 조정 (품목명 등 긴 텍스트 대비)
                worksheet.Column(2).Width = 30;

                // 파일 전송
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Quotation_{quotation.QuoteNumber}.xlsx");
                }
            }
        }

        private async Task<byte[]> GetImageBytes(string imgSrc, HttpClient client)
        {
            // 1. Base64 이미지인 경우
            if (imgSrc.StartsWith("data:image"))
            {
                var base64Data = imgSrc.Split(',')[1];
                return Convert.FromBase64String(base64Data);
            }
            // 2. 웹 URL 또는 상대 경로인 경우
            else
            {
                // 만약 imgSrc가 "/uploads/..." 같은 상대 경로라면 도메인을 붙여야 함
                if (imgSrc.StartsWith("/"))
                {
                    // 실제 서비스 도메인으로 변경 필요 (예: localhost 또는 실운영 주소)
                    // 여기서는 예시로 로컬 파일 시스템에서 읽는다고 가정할 수도 있음
                    string webRootPath = _webHostEnvironment.WebRootPath; // IWebHostEnvironment 주입 필요
                    string filePath = Path.Combine(webRootPath, imgSrc.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        return await System.IO.File.ReadAllBytesAsync(filePath);
                    }
                    return null;
                }
                // http로 시작하는 절대 경로인 경우
                return await client.GetByteArrayAsync(imgSrc);
            }
        }
    }
}
