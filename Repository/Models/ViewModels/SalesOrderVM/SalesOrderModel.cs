using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.SalesOrderVM
{
    public class SalesOrderModel
    {
        public int SalesOrderId { get; set; }
        [Display(Name = "Назва замовлення")]
        public string SalesOrderName { get; set; }
        [Display(Name = "Відділення")]
        public int BranchId { get; set; }
        [Display(Name = "Продавець")]
        public int CustomerId { get; set; }
        [Display(Name = "Дата замовлення")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}", ApplyFormatInEditMode = true)]
        public DateTimeOffset OrderDate { get; set; }
        [Display(Name = "Дата доставки")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}", ApplyFormatInEditMode = true)]
        public DateTimeOffset DeliveryDate { get; set; }
        [Display(Name = "Примітка")]
        public string? Remarks { get; set; }
        [Display(Name = "Сума(грн)")]
        public decimal Amount { get; set; }

        [Display(Name = "Сума без знижки(грн)")]
        public decimal SubTotal { get; set; }
        [Display(Name = "Знижка(%)")]
        public decimal Discount { get; set; }
        [Display(Name = "Вартість доставки(грн)")]
        public decimal Freight { get; set; }
        [Display(Name = "Підсумкова вартість(грн)")]
        public decimal Total { get; set; }
        public SalesOrderModel() { }
        public SalesOrderModel(Models.SalesOrder model) 
        {
            this.SalesOrderId = model.SalesOrderId;
            this.SalesOrderName = model.SalesOrderName;
            this.BranchId = model.BranchId;
            this.CustomerId = model.CustomerId;
            this.OrderDate = model.OrderDate;
            this.DeliveryDate = model.DeliveryDate;
            this.Remarks = model.Remarks;
            this.Amount = model.Amount;
            this.SubTotal = model.SubTotal;
            this.Discount = model.Discount;
            this.Freight = model.Freight;
            this.Total = model.Total;
        }
        public SalesOrder Convert(SalesOrderModel vmodel)
        {
            SalesOrder model = new SalesOrder();
            model.SalesOrderId = vmodel.SalesOrderId;
            model.SalesOrderName = vmodel.SalesOrderName;
            model.BranchId = vmodel.BranchId;
            model.CustomerId = vmodel.CustomerId;
            model.OrderDate = vmodel.OrderDate;
            model.DeliveryDate = vmodel.DeliveryDate;
            model.Remarks = vmodel.Remarks;
            model.Amount = vmodel.Amount;
            model.SubTotal = vmodel.SubTotal;
            model.Discount = vmodel.Discount;
            model.Freight = vmodel.Freight;
            model.Total = vmodel.Total;
            return model;
        }
    }
}
