using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.OrderVM
{
    public class CreateOrderModel
    {
        public int CustomerId { get; set; }
        public OrderType OrderType { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ProductDiscount { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingCharges { get; set; }
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Description { get; set; }
        public DateTime UpdatedAt { get; set; }
        public CreateOrderModel() { }
        public CreateOrderModel(InventoryRepository.Models.Order model)
        {
            CustomerId = model.CustomerId;
            OrderType = model.OrderType;
            OrderStatus = model.OrderStatus;
            SubTotal = model.SubTotal;
            ProductDiscount = model.ProductDiscount;
            Tax = model.Tax;
            ShippingCharges = model.ShippingCharges;
            Total = model.Total;
            CreatedAt = model.CreatedAt;
            Description = model.Description;
            UpdatedAt = model.UpdatedAt;
        }
        public InventoryRepository.Models.Order Convert(CreateOrderModel viewmodel)
        {
            InventoryRepository.Models.Order model = new InventoryRepository.Models.Order();
            model.CustomerId = viewmodel.CustomerId;
            model.OrderType = viewmodel.OrderType;
            model.OrderStatus = viewmodel.OrderStatus;
            model.SubTotal = viewmodel.SubTotal;
            model.ProductDiscount = viewmodel.ProductDiscount;
            model.Tax = viewmodel.Tax;
            model.ShippingCharges = viewmodel.ShippingCharges;
            model.Total = viewmodel.Total;
            model.CreatedAt = viewmodel.CreatedAt;
            model.Description = viewmodel.Description;
            model.UpdatedAt = viewmodel.UpdatedAt;
            return model;
        }
    }
}
