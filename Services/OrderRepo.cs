using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.OrderVM;
using InventoryRepository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public class OrderRepo : IOrderRepo
    {
        private ApplicationDBConext _context;

        public OrderRepo(ApplicationDBConext context)
        {
            _context = context;
        }

        private List<OrderModel> ConvertModelToModelList(List<InventoryRepository.Models.Order> modelList)
        {
            return modelList.Select(x => new OrderModel(x)).ToList();
        }

        public void Add(CreateOrderModel vmodel)
        {
            var model = new CreateOrderModel().Convert(vmodel);
            _context.Order.Add(model);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {

            var model = _context.Order.Find(id);
            if (model != null)
            {
                _context.Order.Remove(model);
                _context.SaveChanges();
            }
        }

        public PagedResult<OrderModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<OrderModel> vmlist = new List<OrderModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                //var modelList = (from o in _context.Order join ct in _context.Customer on o.CustomerId equals ct.CustomerTypeId select o).Skip(excludeRecords).Take(pageSize).ToList();
                var modelList = _context.Order.Skip(excludeRecords).Take(pageSize).ToList();
                //var modelList = _context.Customer.Include(x=>x.CustomerType).Skip(excludeRecords).Take(pageSize).ToList();.
                // Use the total count of all records, not just the current page
                totalCount = (from o in _context.Order join ct in _context.Customer on o.CustomerId equals ct.CustomerTypeId select o).Count();
                vmlist = ConvertModelToModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<OrderModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }


        public OrderModel GetById(int id)
        {
            var model = _context.Order.Include(x => x.Customer).Where(x => x.Id == id).FirstOrDefault();
            if (model == null)
                return null;
            var vmodel = new OrderModel(model);
            return vmodel;
        }

        public void Update(OrderModel viewmodel)
        {
            var model = _context.Order.Where(x => x.Id == viewmodel.Id).FirstOrDefault();
            if (model != null)
            {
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
            }
            _context.SaveChanges();
        }

    }
}
