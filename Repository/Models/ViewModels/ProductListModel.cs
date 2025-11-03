using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class ProductListModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }
        public string? ProductCode { get; set; }
        public string? Description { get; set; }
        public double? Price { get; set; }
        public int? BranchId { get; set; }
        public int? UnitOfMeasureId { get; set; }
    }
}
