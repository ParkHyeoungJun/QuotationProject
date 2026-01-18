using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using QuotationProject.Utils.IRepository;

namespace QuotationProject.Controllers
{
    public class CalendarController : Controller
    {
        private readonly ILogger<CalendarController> _logger;

        private readonly IScheduleRepository _scheduleRepository;
        private readonly IHolidayRepository _holidayRepository;
        private readonly IWebHostEnvironment _webHostEnvironment; // 필드 추가
        public CalendarController
        (
            ILogger<CalendarController> logger,
            IScheduleRepository scheduleRepository,
            IHolidayRepository holidayRepository,
            IWebHostEnvironment webHostEnvironment // 매개변수 추가
         )
        {
            _holidayRepository = holidayRepository;
            _logger = logger;
            _scheduleRepository = scheduleRepository;
            _webHostEnvironment = webHostEnvironment;
        }



        public IActionResult Index()
        {
            return View();
        }

        // 1. FullCalendar에 데이터 제공 (일정 + 휴무일 병합)
        [HttpGet]
        public async Task<IActionResult> GetEvents(DateTime start, DateTime end)
        {
            var schedules = await _scheduleRepository.GetSchedulesAsync(start, end);
            var holidays = await _holidayRepository.GetHolidaysAsync(start, end);
            // 휴무일을 일정 형식으로 변환 (null 허용 참조형 일치)
            var holidaySchedules = holidays.Select(h => new
            {
                id = "h"+h.Id,
                title = h.Name,
                start = h.Date,
                end = h.Date.AddDays(1),
                color = (string?)"#3788d8", // string?으로 캐스팅
                description = (string?)"Holiday" // string?으로 캐스팅
            });
            // 일정과 휴무일 병합
            var events = new List<object>();

            foreach (var s in schedules)
            {
                events.Add(new
                {
                    id = "s_" + s.Id,
                    title = s.Title,
                    start = s.Start,
                    end = s.End,
                    // [수정] DB에 저장된 색상이 있으면 쓰고, 없으면 기본 파란색
                    color = !string.IsNullOrEmpty(s.Color) ? s.Color : "#3788d8"
                });
            }

            foreach (var h in holidays)
            {
                events.Add(new
                {
                    id = "h_" + h.Id,
                    title = h.Name,
                    start = h.Date.ToString("yyyy-MM-dd"),
                    //display = "background", // 배경으로만 표시 수정 모드 불가
                    backgroundColor = "#ff9f89", // 휴무일 고정 색상
                    allDay = true
                });
            }

            return Json(events);
        }



        // 2. 일정 또는 휴무일 저장 (POST)
        [HttpPost]
        public async Task<IActionResult> AddEvent(string title, string start, string end, string color, string type)
        {
            if (type == "schedule")
            {
                var schedule = new QuotationProject.Utils.Models.Schedule
                {
                    Title = title,
                    Start = DateTime.Parse(start),
                    End = DateTime.Parse(end),
                    Color = color, // 기본 색상
                    //all
                    Description = "schedule"
                };
                await _scheduleRepository.Addasync(schedule);
            }
            else if (type == "holiday")
            {
                var holiday = new QuotationProject.Utils.Models.Holiday
                {
                    Name = title,
                    Date = DateTime.Parse(start),
                    IsRecurring = false
                };
                await _holidayRepository.Addasync(holiday);
            }
            return Ok();
        }

        // 3. 일정 또는 휴무일 삭제 (DELETE)
        [HttpPost]
        public async Task<IActionResult> DeleteEvent(int id, string type)
        {
            if (type == "schedule")
            {
                var schedule = new QuotationProject.Utils.Models.Schedule { Id = id };
                await _scheduleRepository.Deleteasync(schedule);
            }
            else if (type == "holiday")
            {
                var holiday = new QuotationProject.Utils.Models.Holiday { Id = id };
                await _holidayRepository.Deleteasync(holiday);
            }
            return Ok();
        }

        // 4. 일정 또는 휴무일 수정 (PUT)
        [HttpPost]
        public async Task<IActionResult> UpdateEvent(string id, string title, string start, string end, string color, string type)
        {
            var parts = id.Split('_');
            type = parts[0];
            int idValue = int.Parse(parts[1]);


            if (type == "s")
            {
                var schedule = new QuotationProject.Utils.Models.Schedule
                {
                    Id = idValue,
                    Title = title,
                    Start = DateTime.Parse(start),
                    End = DateTime.Parse(end),
                    Color = color,
                    Description = "schedule"
                };
                await _scheduleRepository.UpdateAsync(schedule);
            }
            else if (type == "h")
            {
                var holiday = new QuotationProject.Utils.Models.Holiday
                {
                    Id = idValue,                    
                    Name = title,
                    Date = DateTime.Parse(start),
                    IsRecurring = false
                };
                await _holidayRepository.Updateasync(holiday);
            }
            return Ok();
        }

    }
}
