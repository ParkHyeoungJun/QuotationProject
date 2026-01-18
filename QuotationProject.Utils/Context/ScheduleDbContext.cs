using Microsoft.EntityFrameworkCore;
using QuotationProject.Utils.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuotationProject.Utils.Context
{
    public class ScheduleDbContext : DbContext
    {
        public ScheduleDbContext(DbContextOptions<ScheduleDbContext> options) : base(options)
        {
            
        }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Holiday> Holidays { get; set; } 
    }
}
