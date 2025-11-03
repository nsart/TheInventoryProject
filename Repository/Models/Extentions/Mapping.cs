using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.SalesOLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.Extentions
{
    public static class Mapping
    {
        public static IEnumerable<SalesOrderLineModel> ModelToVM(this IEnumerable<SalesOrderLine> salesOrderLines)
        {
            List<SalesOrderLineModel> list = new List<SalesOrderLineModel>();
            foreach (var sol in salesOrderLines)
            {
                list.Add(new SalesOrderLineModel()
                {
                    SalesOrderLineId = sol.SalesOrderLineId,
                    SalesOrderId = sol.SalesOrderId,
                    ProductId = sol.ProductId,
                    Description = sol.Description,
                    Quantity = sol.Quantity,
                    Price = sol.Price,
                    Amount = sol.Amount,
                    DiscountPercentage = sol.DiscountPercentage,
                    DiscountAmount = sol.DiscountAmount,
                    SubTotal = sol.SubTotal,
                    TaxPercentage = sol.TaxPercentage,
                    TaxAmount = sol.TaxAmount,
                    Total = sol.Total,
                });
            }
            return list;
        }

        public static IEnumerable<CustomerTypeListModel> ModelToVM(this IEnumerable<InventoryRepository.Models.CustomerType> customerType)
        {
            List<CustomerTypeListModel> list = new List<CustomerTypeListModel>();

            foreach (var ct in customerType)
            {
                list.Add(new CustomerTypeListModel()
                {
                    CustomerTypeId = ct.CustomerTypeId,
                    CustomerTypeName = ct.CustomerTypeName,                    
                    Description = ct.Description
                });
            }
            return list;
        }

        public static IEnumerable<CustomerListModel> ModelToVM(this IEnumerable<InventoryRepository.Models.Customer> customers)
        {
            List<CustomerListModel> list = new List<CustomerListModel>();

            foreach (var cstm in customers)
            {
                list.Add(new CustomerListModel()
                {
                    CustomerId = cstm.CustomerId,
                    CustomerName = cstm.CustomerName,
                    CustomerTypeId = (int)cstm.CustomerTypeId,
                    Address = cstm.Address,
                    City = cstm.City,
                    State = cstm.State,
                    ZipCode = cstm.ZipCode,
                    Phone = cstm.Phone,
                    Email = cstm.Email,
                    ContactPerson = cstm.ContactPerson
                });
            }
            return list;
        }
       
        public static IQueryable<ProductListModel> ModelToVM(this IQueryable<Product> products)
        {
            return products.Select(pr => new ProductListModel
            {
                ProductId = pr.ProductId,
                ProductName = pr.ProductName,
                ProductCode = pr.ProductCode,
                Description = pr.Description,
                Price = (double)pr.Price,                
                BranchId = (int)pr.BranchId,
                UnitOfMeasureId = (int)pr.UnitOfMeasureId
            });
        }
    }
}
