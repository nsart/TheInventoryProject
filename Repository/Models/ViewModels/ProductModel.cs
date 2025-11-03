using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class ProductModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? ProductCode { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? BranchId { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public ProductModel() { }

        public ProductModel(Product model)
        {
            ProductId = model.ProductId;
            ProductName = model.ProductName;
            ProductCode = model.ProductCode;
            Description = model.Description;
            Price = model.Price.HasValue ? (decimal)model.Price.Value : null;            
            BranchId = model.BranchId.HasValue ? (int)model.BranchId :null;
            UnitOfMeasureId = model.UnitOfMeasureId.HasValue ? (int)model.UnitOfMeasureId:null;
        }
    }
}
