using Microsoft.EntityFrameworkCore;
using QuotationProject.Utils.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuotationProject.Utils.Context 
{ 
    public class QuotationDbContext :DbContext
    {
        public QuotationDbContext(DbContextOptions<QuotationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Quotation 엔티티 설정
           // modelBuilder.Entity<Quotation>()
             //   .Property(p => p.TotalAmount)
             //   .HasPrecision(18, 2); // 전체 18자리, 소수점 2자리

            // QuotationItem 엔티티 설정
            //modelBuilder.Entity<QuotationItem>(entity =>
            //{
            //   // entity.Property(e => e.Amount).HasPrecision(18, 2);
            //    entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            //});
        }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<QuotationItem> QuotationItems { get; set; }
    }
}
