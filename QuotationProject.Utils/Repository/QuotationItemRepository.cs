using QuotationProject.Utils.Context;
using QuotationProject.Utils.IRepository;
using QuotationProject.Utils.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuotationProject.Utils.Repository
{
    public class QuotationItemRepository : IQuotationItemRepository
    {

        private readonly QuotationDbContext _context;

        public QuotationItemRepository(QuotationDbContext context )
        {
            _context = context;
        }

        public async Task AddAsync(QuotationItem quotationItem)
        {
            await _context.QuotationItems.AddAsync(quotationItem);//.AddAsync(quotation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var existingQuotationItem = _context.QuotationItems.Find(id);
            if (existingQuotationItem != null) {
                _context.QuotationItems.Remove(existingQuotationItem);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<QuotationItem?> GetByIdAsync(long id)
        {
            return await _context.QuotationItems.FindAsync(id);
        }

        public async Task ModfiyAsunc(QuotationItem quotationItem)
        {
            var existingQuotationItem = _context.QuotationItems.Find(quotationItem.Id);
            if (existingQuotationItem != null)
            {
                existingQuotationItem.Quantity = quotationItem.Quantity;
                existingQuotationItem.UnitPrice = quotationItem.UnitPrice;
                _context.Entry(existingQuotationItem).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(long id)
        {
            var existingQuotationItem = _context.QuotationItems.Find(id);
            if (existingQuotationItem != null)
            {
                _context.QuotationItems.Remove(existingQuotationItem);

                await _context.SaveChangesAsync();
            }
        }
    }
}
