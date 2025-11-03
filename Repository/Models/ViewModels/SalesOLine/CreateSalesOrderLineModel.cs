using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.SalesOLine
{
    public class CreateSalesOrderLineModel
    {
        public int SalesOrderLineId { get; set; }
        [Display(Name = "Замовлення на продаж")]
        public int SalesOrderId { get; set; }       
        [Display(Name = "Товар")]
        public int ProductId { get; set; }
        [Display(Name = "Опис")]
        public string Description { get; set; }
        [Display(Name = "Кількість")]
        [UIHint("decimalEditor")]
        public decimal Quantity { get; set; }
        [Display(Name = "Ціна(грн)")]
        [UIHint("decimalEditor")]
        public decimal Price { get; set; }
        [Display(Name = "Знижка(%)")]        
        [UIHint("decimalEditor")]
        public decimal DiscountPercentage { get; set; }   
        [Display(Name = "Комісія(%)")]        
        [UIHint("decimalEditor")]
        public decimal TaxPercentage { get; set; }
        public CreateSalesOrderLineModel() { }
        public CreateSalesOrderLineModel(SalesOrderLine model)
        {
            SalesOrderLineId = model.SalesOrderLineId;
            SalesOrderId = model.SalesOrderId;
            ProductId = model.ProductId;
            Description = model.Description;
            Quantity = model.Quantity;
            Price = model.Price;
            DiscountPercentage = model.DiscountPercentage;
            TaxPercentage = model.TaxPercentage;
        }
        public SalesOrderLine Convert(CreateSalesOrderLineModel vmodel)
        {
            SalesOrderLine model = new SalesOrderLine();
            model.SalesOrderLineId = vmodel.SalesOrderLineId;
            model.SalesOrderId = vmodel.SalesOrderId;
            model.ProductId = vmodel.ProductId;
            model.Description = vmodel.Description;
            model.Quantity = vmodel.Quantity;
            model.Price = vmodel.Price;
            model.DiscountPercentage = vmodel.DiscountPercentage;
            model.TaxPercentage = vmodel.TaxPercentage;
            return model;
        }
    }
}
