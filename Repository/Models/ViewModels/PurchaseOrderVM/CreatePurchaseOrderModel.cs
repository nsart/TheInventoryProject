using InventoryRepository.Models.ViewModels.SalesOrderVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.PurchaseOrderVM
{
    public class CreatePurchaseOrderModel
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
        [Display(Name = "Знижка(%)")]
        public decimal Discount { get; set; }

        [Display(Name = "Вартість доставки(грн)")]
        public decimal Freight { get; set; }
        public CreatePurchaseOrderModel() { }
        public CreatePurchaseOrderModel(PurchaseOrder model)
        {
            PurchaseOrderId = model.PurchaseOrderId;
            PurchaseOrderName = model.PurchaseOrderName;
            BranchId = model.BranchId;
            VendorId = model.VendorId;
            OrderDate = model.OrderDate;
            DeliveryDate = model.DeliveryDate;
            Remarks = model.Remarks;
            Discount = model.Discount;
            Freight = model.Freight;
        }
        public PurchaseOrder Convert(CreatePurchaseOrderModel vmodel)
        {
            PurchaseOrder model = new PurchaseOrder();
            model.PurchaseOrderId = vmodel.PurchaseOrderId;
            model.PurchaseOrderName = vmodel.PurchaseOrderName;
            model.BranchId = vmodel.BranchId;
            model.VendorId = vmodel.VendorId;
            model.OrderDate = vmodel.OrderDate;
            model.DeliveryDate = vmodel.DeliveryDate;
            model.Remarks = vmodel.Remarks;
            model.Discount = vmodel.Discount;
            model.Freight = vmodel.Freight;
            return model;
        }
    }
}
