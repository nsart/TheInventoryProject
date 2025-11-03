using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.SalesOrderVM
{
    public class CreateSalesOrderModel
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
        [Display(Name = "Знижка(%)")]
        public decimal Discount { get; set; }
        [Display(Name = "Вартість доставки(грн)")]
        public decimal Freight { get; set; }
        public CreateSalesOrderModel() { }
        public CreateSalesOrderModel(SalesOrder model)
        {
            SalesOrderId = model.SalesOrderId;
            SalesOrderName = model.SalesOrderName;
            BranchId = model.BranchId;
            CustomerId = model.CustomerId;
            OrderDate = model.OrderDate;
            DeliveryDate = model.DeliveryDate;
            Remarks = model.Remarks;
            Discount = model.Discount;
            Freight = model.Freight;
        }
        public SalesOrder Convert(CreateSalesOrderModel vmodel) 
        {
            SalesOrder model = new SalesOrder();
            model.SalesOrderId = vmodel.SalesOrderId;
            model.SalesOrderName = vmodel.SalesOrderName;
            model.BranchId = vmodel.BranchId;
            model.CustomerId = vmodel.CustomerId;
            model.OrderDate = vmodel.OrderDate;
            model.DeliveryDate = vmodel.DeliveryDate;
            model.Remarks = vmodel.Remarks;
            model.Discount = vmodel.Discount;
            model.Freight = vmodel.Freight;
            return model; 
        }
    }
}
