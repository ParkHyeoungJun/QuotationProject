using QuotationProject.Utils.Models;

namespace QuotationProject.Utils.IRepository
{
    public interface IScheduleRepository
    {
        Task Addasync(Schedule schedule);
        Task Deleteasync(Schedule schedule);
        Task UpdateAsync(Schedule schedule);
        Task <List<Schedule>> GetSchedulesAsync(DateTime start,DateTime end);
    }
}
