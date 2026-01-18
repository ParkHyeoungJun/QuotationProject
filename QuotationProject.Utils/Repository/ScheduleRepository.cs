using Microsoft.EntityFrameworkCore;
using QuotationProject.Utils.Context;
using QuotationProject.Utils.IRepository;
using QuotationProject.Utils.Models;

namespace QuotationProject.Utils.Repository
{
    public class ScheduleRepository : IScheduleRepository
    {
        private ScheduleDbContext _context;
        public ScheduleRepository(ScheduleDbContext context)
        {
            _context = context;
        }
        public async Task Addasync(Schedule schedule)
        {
            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();
        }

        public async Task Deleteasync(Schedule schedule)
        {
          var existingSchedule = await _context.Schedules.FindAsync(schedule.Id);
            if (existingSchedule != null)
            {
                _context.Schedules.Remove(existingSchedule);                
            }
            await _context.SaveChangesAsync();
        }

        public async Task<List<Schedule>> GetSchedulesAsync(DateTime start, DateTime end)
        {
            return await _context.Schedules
                .Where(s => s.Start >= start && s.End <= end)
                .ToListAsync();
        }

        public async Task UpdateAsync(Schedule schedule)
        {
            var existingSchedule = await _context.Schedules.FindAsync(schedule.Id);
            if (existingSchedule != null)
            {
                existingSchedule.Title = schedule.Title;
                existingSchedule.Start = schedule.Start;
                existingSchedule.End = schedule.End;
                existingSchedule.Description = schedule.Description;
                existingSchedule.Color = schedule.Color;
                _context.Entry(existingSchedule).State = Microsoft.EntityFrameworkCore.EntityState.Modified;                
            }
            await _context.SaveChangesAsync();
        }
    }
}
