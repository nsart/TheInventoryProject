using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        public string ProductName { get; set; }
        public string? ProductCode { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        [Display(Name = "Відділення складу")]
        public int? BranchId { get; set; }
        [Display(Name = "ОВТ")]
        public int? UnitOfMeasureId { get; set; }
    }
}
