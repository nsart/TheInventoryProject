using InventoryRepository.Models.ViewModels.SalesOLine;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.PurchaseOLine
{
    public class PurchaseOrderLineModel
    {
        public int PurchaseOrderLineId { get; set; }
        [Display(Name = "Замовлення на купівлю")]
        public int PurchaseOrderId { get; set; }

        [Display(Name = "Товар")]
        public int ProductId { get; set; }
        public string Description { get; set; }
        [Display(Name = "Кількість")]
        [UIHint("decimalEditor")]
        public decimal Quantity { get; set; }
        [Display(Name = "Ціна(грн)")]
        [UIHint("decimalEditor")]
        public decimal Price { get; set; }
        [Display(Name = "Сума(грн)")]
        public decimal Amount { get; set; }
        [Display(Name = "Знижка(%)")]
        [UIHint("decimalEditor")]
        public decimal DiscountPercentage { get; set; }
        [Display(Name = "Сума знижки(грн)")]
        public decimal DiscountAmount { get; set; }
        [Display(Name = "Проміжна сума зі знижкою(грн)")]
        public decimal SubTotal { get; set; }
        [Display(Name = "Комісія(%)")]
        [UIHint("decimalEditor")]
        public decimal TaxPercentage { get; set; }
        [Display(Name = "Сума комісії(грн)")]
        public decimal TaxAmount { get; set; }
        [Display(Name = "Підсумкова вартість(грн)")]
        public decimal Total { get; set; }
        public PurchaseOrderLineModel() { }
        public PurchaseOrderLineModel(Models.PurchaseOrderLine model) 
        {
            this.PurchaseOrderLineId = model.PurchaseOrderLineId;
            this.PurchaseOrderId = model.PurchaseOrderId;
            this.ProductId = model.ProductId;
            this.Description = model.Description;
            this.Quantity = model.Quantity;
            this.Price = model.Price;
            this.Amount = model.Amount;
            this.DiscountPercentage = model.DiscountPercentage;
            this.DiscountAmount = model.DiscountAmount;
            this.SubTotal = model.SubTotal;
            this.TaxPercentage = model.TaxPercentage;
            this.TaxAmount = model.TaxAmount;
            this.Total = model.Total;
        }
        public PurchaseOrderLine Convert(PurchaseOrderLineModel vmodel) 
        {
            PurchaseOrderLine model = new PurchaseOrderLine();
            model.PurchaseOrderLineId = vmodel.PurchaseOrderLineId;
            model.PurchaseOrderId = vmodel.PurchaseOrderId;
            model.ProductId = vmodel.ProductId;
            model.Description = vmodel.Description;
            model.Quantity = vmodel.Quantity;
            model.Price = vmodel.Price;
            model.Amount = vmodel.Amount;
            model.DiscountPercentage = vmodel.DiscountPercentage;
            model.DiscountAmount = vmodel.DiscountAmount;
            model.SubTotal = vmodel.SubTotal;
            model.TaxPercentage = vmodel.TaxPercentage;
            model.TaxAmount = vmodel.TaxAmount;
            model.Total = vmodel.Total;
            return model;
        }
    }
}
