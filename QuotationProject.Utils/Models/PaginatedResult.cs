using System;
using System.Collections.Generic;
using System.Text;

namespace QuotationProject.Utils.Models
{
    public class PaginatedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>(); // 현재 페이지 데이터
        public int TotalCount { get; set; }      // 전체 데이터 개수
        public int PageIndex { get; set; }       // 현재 페이지 번호
        public int PageSize { get; set; }        // 페이지 당 개수
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize); // 전체 페이지 수 계산

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

       
    }
}
