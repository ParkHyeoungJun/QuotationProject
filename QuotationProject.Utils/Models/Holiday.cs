using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuotationProject.Utils.Models
{
    [Table("Holiday")]
    public class Holiday
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime Date { get; set; } // 날짜
        public bool IsRecurring { get; set; }
    }
}
