using Microsoft.EntityFrameworkCore;
using QuotationProject.Utils.Context;
using QuotationProject.Utils.IRepository;
using QuotationProject.Utils.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace QuotationProject.Utils.Repository
{
    public class HolidayRepository : IHolidayRepository
    {
        private ScheduleDbContext _context;

        public HolidayRepository(ScheduleDbContext context)
        {
            _context = context;
        }

        public async Task Addasync(Holiday holiday)
        {
            await _context.Holidays.AddAsync(holiday);
            await _context.SaveChangesAsync();
        }

        public async Task Deleteasync(Holiday holiday)
        {
            var existingHoliday = await _context.Holidays.FindAsync(holiday.Id);
            if (existingHoliday != null)
            {
                _context.Holidays.Remove(existingHoliday);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<List<Holiday>> GetHolidaysAsync(DateTime start, DateTime end)
        {
            //return await _context.Holidays
            //    .Where(h => h.Date >= start && h.Date <= end)
            //    .ToListAsync();
            return await _context.Holidays
              .Where(s => s.Date >= start && s.Date <= end)
              .ToListAsync();
        }

        public async Task Updateasync(Holiday holiday)
        {
            var existingHoliday = await _context.Holidays.FindAsync(holiday.Id);
            if (existingHoliday != null)
            {
                existingHoliday.Name = holiday.Name;
                existingHoliday.Date = holiday.Date;
                existingHoliday.IsRecurring = holiday.IsRecurring;
                _context.Entry(existingHoliday).State = Microsoft.EntityFrameworkCore.EntityState.Modified;                
            }
            await _context.SaveChangesAsync();
        }
    }
}
