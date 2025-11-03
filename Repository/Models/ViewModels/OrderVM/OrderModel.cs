using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryRepository.Models;

namespace InventoryRepository.Models.ViewModels.OrderVM
{
    public class OrderModel
    {
        public OrderModel(Models.Order model)
        {
            this.Id = model.Id;
            this.CustomerId = model.CustomerId;
            this.OrderType = model.OrderType;
            this.OrderStatus = model.OrderStatus;
            this.SubTotal = model.SubTotal;
            this.ProductDiscount = model.ProductDiscount;
            this.Tax = model.Tax;
            this.ShippingCharges = model.ShippingCharges;
            this.Total = model.Total;
            this.CreatedAt = model.CreatedAt;
            this.Description = model.Description;
            this.UpdatedAt = model.UpdatedAt;
        }
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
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
        public OrderModel() { }

        public Order Convert(OrderModel viewmodel)
        {
            Order model = new Order();
            model.Id = viewmodel.Id;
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
