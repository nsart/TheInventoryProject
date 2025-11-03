using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models
{
    public class SalesOrderLine
    {
        public int SalesOrderLineId { get; set; }
        [Display(Name = "Sales Order")]
        public int SalesOrderId { get; set; }
        [Display(Name = "Sales Order")]
        public SalesOrder SalesOrder { get; set; }
        [Display(Name = "Product Item")]
        public int ProductId { get; set; }
        public string Description { get; set; }
        
        public decimal Quantity { get; set; }
        
        public decimal Price { get; set; }
        
        public decimal Amount { get; set; }
        [Display(Name = "Disc %")]
        
        public decimal DiscountPercentage { get; set; }
        
        public decimal DiscountAmount { get; set; }
        
        public decimal SubTotal { get; set; }
        [Display(Name = "Tax %")]
        
        public decimal TaxPercentage { get; set; }
        
        public decimal TaxAmount { get; set; }
        
        public decimal Total { get; set; }
    }
}
