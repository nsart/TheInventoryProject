using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.SalesOLine
{
    public class SalesOrderLineListModel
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
        public SalesOrderLineListModel() { }
        public SalesOrderLineListModel(SalesOrderLine model)
        {
            SalesOrderLineId = model.SalesOrderLineId;
            SalesOrderId = model.SalesOrderId;
            ProductId = model.ProductId;
            Description = model.Description;
            Quantity = model.Quantity;
            Price = model.Price;
            Amount = model.Amount;
            DiscountPercentage = model.DiscountPercentage;
            DiscountAmount = model.DiscountAmount;
            SubTotal = model.SubTotal;
            TaxPercentage = model.TaxPercentage;
            TaxAmount = model.TaxAmount;
            Total = model.Total;
        }
    }
}
