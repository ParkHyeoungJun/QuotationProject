using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace QuotationProject.Utils.Models
{
    [Table("Quotation")]
    public class Quotation
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public long  Id { get; set; }

        [Required, Display(Name = "견적 번호")]
        public string QuoteNumber { get; set; }
        [Column(TypeName = "nvarchar(200)")] // N을 붙여 유니코드 지원
        [Required, Display(Name = "고객사명")]
        public string ClientName { get; set; }

        [Display(Name = "견적 일자")]
        public DateTime QuoteDate { get; set; } = DateTime.Now;

        [Column(TypeName = "nvarchar(max)")] // 한글(유니코드) 지원 및 무제한 용량
        public string Context { get; set; }
        // 상세 항목과의 관계
        public List<QuotationItem> Items { get; set; } = new List<QuotationItem>();

        //[NotMapped]
        public decimal TotalAmount { get; set; } //=> Items.Sum(i => i.Quantity * i.UnitPrice);

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
