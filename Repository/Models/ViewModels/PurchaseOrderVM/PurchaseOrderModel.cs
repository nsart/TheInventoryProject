using InventoryRepository.Models.ViewModels.SalesOrderVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.PurchaseOrderVM
{
    public class PurchaseOrderModel
    {
        public int PurchaseOrderId { get; set; }
        [Display(Name = "Назва замовлення")]
        public string PurchaseOrderName { get; set; }
        [Display(Name = "Відділення")]
        public int BranchId { get; set; }
        [Display(Name = "Покупець")]
        public int VendorId { get; set; }
        [Display(Name = "Дата замовлення")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}", ApplyFormatInEditMode = true)]
        public DateTimeOffset OrderDate { get; set; }
        [Display(Name = "Дата доставки")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}", ApplyFormatInEditMode = true)]
        public DateTimeOffset DeliveryDate { get; set; }
        [Display(Name = "Примітка")]
        public string Remarks { get; set; }
        [Display(Name = "Сума(грн)")]
        public decimal Amount { get; set; }

        [Display(Name = "Сумабез знижки(грн)")]
        public decimal SubTotal { get; set; }
        [Display(Name = "Знижка(%)")]
        public decimal Discount { get; set; }
        [Display(Name = "Вартість доставки(грн)")]
        public decimal Freight { get; set; }
        [Display(Name = "Підсумкова вартість(грн)")]
        public decimal Total { get; set; }
        public PurchaseOrderModel() { }
        public PurchaseOrderModel(Models.PurchaseOrder model)
        {
            this.PurchaseOrderId = model.PurchaseOrderId;
            this.PurchaseOrderName = model.PurchaseOrderName;
            this.BranchId = model.BranchId;
            this.VendorId = model.VendorId;
            this.OrderDate = model.OrderDate;
            this.DeliveryDate = model.DeliveryDate;
            this.Remarks = model.Remarks;
            this.Amount = model.Amount;
            this.SubTotal = model.SubTotal;
            this.Discount = model.Discount;
            this.Freight = model.Freight;
            this.Total = model.Total;

        }
        public PurchaseOrder Convert(PurchaseOrderModel vmodel)
        {
            PurchaseOrder model = new PurchaseOrder();
            model.PurchaseOrderId = vmodel.PurchaseOrderId;
            model.PurchaseOrderName = vmodel.PurchaseOrderName;
            model.BranchId = vmodel.BranchId;
            model.VendorId = vmodel.VendorId;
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
