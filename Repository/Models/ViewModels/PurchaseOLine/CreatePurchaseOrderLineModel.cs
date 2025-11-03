using InventoryRepository.Models.ViewModels.SalesOLine;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.PurchaseOLine
{
    public class CreatePurchaseOrderLineModel
    {
        public int PurchaseOrderLineId { get; set; }
        [Display(Name = "Замовлення на купівлю")]
        public int PurchaseOrderId { get; set; }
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
        public CreatePurchaseOrderLineModel() { }
        public CreatePurchaseOrderLineModel(PurchaseOrderLine model)
        {
            PurchaseOrderLineId = model.PurchaseOrderLineId;
            PurchaseOrderId = model.PurchaseOrderId;
            ProductId = model.ProductId;
            Description = model.Description;
            Quantity = model.Quantity;
            Price = model.Price;
            DiscountPercentage = model.DiscountPercentage;
            TaxPercentage = model.TaxPercentage;
        }
        public PurchaseOrderLine Convert(CreatePurchaseOrderLineModel vmodel) 
        {
            PurchaseOrderLine model = new PurchaseOrderLine();
            model.PurchaseOrderLineId = vmodel.PurchaseOrderLineId;
            model.PurchaseOrderId = vmodel.PurchaseOrderId;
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
