using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuotationProject.Utils.Models
{
    [Table("QuotationItems")]
    public class QuotationItem
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public long Id { get; set; }

        public long QuotationId { get; set; } // 외래키

        [Required, Display(Name = "품목명")]
        public string ProductName { get; set; }

        [Range(1, 10000)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [ForeignKey("QuotationId")]
        public Quotation Quotation { get; set; }
    }
}
