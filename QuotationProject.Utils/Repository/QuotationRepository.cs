using Microsoft.EntityFrameworkCore;
using QuotationProject.Utils.Context;
using QuotationProject.Utils.IRepository;
using QuotationProject.Utils.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace QuotationProject.Utils.Repository
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly QuotationDbContext _context;
        public QuotationRepository(QuotationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 입력된 견적서를 추가합니다. 
        /// </summary>
        /// <param name="quotation"></param>
        /// <returns></returns>
        public async Task AddAsync(Quotation quotation)
        {
            decimal TotalAmount = 0;
            foreach (var i in quotation.Items)
            {
                TotalAmount += i.UnitPrice * i.Quantity;
            }
            quotation.TotalAmount = TotalAmount;
            // TotalAmount 계산은 Quotation 객체 생성 시점에서 처리되어야 합니다.
            // 이 메서드에서는 TotalAmount를 직접 할당하지 않습니다.
            await _context.Quotations.AddAsync(quotation);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 수정된 견적서를 업데이트합니다.
        /// </summary>
        /// <param name="quotation"></param>
        /// <returns></returns>
        public async Task UpdateAsync(Quotation quotation)
        {
            var existingQuotation = _context.Quotations.Find(quotation.Id);
            if (existingQuotation != null)
            {
                existingQuotation.ClientName = quotation.ClientName;
                existingQuotation.QuoteDate = quotation.QuoteDate;
                existingQuotation.TotalAmount = quotation.TotalAmount;
                existingQuotation.Items = quotation.Items;
                _context.Entry(existingQuotation).State = Microsoft.EntityFrameworkCore.EntityState.Modified;               
            }
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 견적서 아이디로 견적서를 삭제합니다. 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DeleteAsync(long id)
        {
            var quotation = _context.Quotations.Find(id);
            if (quotation != null)
            {
                _context.Quotations.Remove(quotation);
               
            }
            await _context.SaveChangesAsync();
        }

        public async Task<Quotation> GetByIdAsync(long id)
        {
#pragma warning disable CS8603 // 가능한 null 참조 반환입니다.
            return await _context.Quotations
                             .Include(q => q.Items)
                             .FirstOrDefaultAsync(q => q.Id == id);
#pragma warning restore CS8603 // 가능한 null 참조 반환입니다.
        }

        public async Task<PaginatedResult<Quotation>> GetQuotationsPagedAsync(int pageIndex, int pageSize, string Searchfield, string SearchText)
        {
            var query = _context.Quotations.AsNoTracking(); // 읽기 전용이면 AsNoTracking으로 성능 향상

            if (!string.IsNullOrEmpty(SearchText))
            {
                switch (Searchfield)
                {
                    case "QuoteNumber":
                        query = query.Where(q => q.QuoteNumber.Contains(SearchText));
                        break;
                    case "ClientName":
                        query = query.Where(q => q.ClientName.Contains(SearchText));
                        break;
                    case "Context":
                        query = query.Where(q => q.Context.Contains(SearchText));
                        break;
                    default:
                        break;
                }
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .Include(q => q.Items)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<Quotation>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };  
        }

        public async Task<PaginatedResult<Quotation>> PaginatedResultAsync(int pageIndex, int pageSize)
        {
            // 1. 쿼리 정의 (AsNoTracking으로 성능 최적화)
            // 1. 쿼리 시작 (필터링이 필요하다면 여기서 Where 절 추가)
            var query = _context.Quotations.AsNoTracking(); // 읽기 전용이면 AsNoTracking으로 성능 향상

            // 2. 전체 개수 조회
            var totalCount = await query.CountAsync();//query.CountAsync();

            // 3. 실제 데이터 조회
            // 반드시 OrderBy를 추가해야 페이징이 정확하게 작동합니다.
            var items = await query
                .OrderByDescending(q => q.Id) // 혹은 q.CreatedAt 등 정렬 기준 필수
                .Skip((pageIndex) * pageSize)
                .Take(pageSize)
                .Include(q => q.Items) // 자식 엔티티 로드
                .ToListAsync();

            // 4. 결과 반환
            return new PaginatedResult<Quotation>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            //throw new NotImplementedException();
        }

        
    }
}
