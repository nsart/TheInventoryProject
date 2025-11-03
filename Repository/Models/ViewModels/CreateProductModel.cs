using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class CreateProductModel
    {
        [Display(Name = "ID Товару")]
        public int ProductId { get; set; }
        [Display(Name = "Найменування товару")]
        public string ProductName { get; set; }
        [Display(Name = "Код товару")]
        public string? ProductCode { get; set; }
        [Display(Name = "Опис товару")]
        public string? Description { get; set; }
        [Display(Name = "Ціна товару")]
        public decimal? Price { get; set; }
        [Display(Name = "Id Віддідення складу")]
        public int? BranchId { get; set; }
        [Display(Name = "Одиниця виміру")]
        public int? UnitOfMeasureId { get; set; }
        public Product VMToModel()
        {
            return new Product
            {
                ProductId = ProductId,
                ProductName = ProductName,
                ProductCode = ProductCode,
                Description = Description,
                Price = Price,                
                BranchId = BranchId,
                UnitOfMeasureId = UnitOfMeasureId
            };

        }
    }
}
