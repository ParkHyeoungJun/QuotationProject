
using QuotationProject.Utils.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuotationProject.Utils.IRepository
{
    public interface IQuotationRepository
    {
        Task<PaginatedResult<Quotation>> GetQuotationsPagedAsync(int pageIndex, int pageSize,string Searchfield,string SearchText);
        Task<PaginatedResult<Quotation>> PaginatedResultAsync(int pageIndex, int pageSize);


        Task<Quotation> GetByIdAsync(long id);
        Task AddAsync(Quotation quotation); // 리턴 타입 Task 필수
        Task UpdateAsync(Quotation quotation);
        Task DeleteAsync(long id);
        //Task<int> QuotationsCount { get; }
    }
}
