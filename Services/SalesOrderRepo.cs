using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Models.ViewModels.SalesOrderVM;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static InventoryServices.Additional.MenuCategories;

namespace InventoryServices
{
    public class SalesOrderRepo : ISalesOrderRepo
    {
        private ApplicationDBConext _context;

        public SalesOrderRepo(ApplicationDBConext context)
        {
            _context = context;
        }


        private void UpdateSalesOrder(int salesOrderId)
        {
            try
            {
                
                var salesOrder = _context.SalesOrder
                    .Where(x => x.SalesOrderId.Equals(salesOrderId))
                    .FirstOrDefault();

                if (salesOrder != null)
                {
                    var lines = _context.SalesOrderLine.Where(x => x.SalesOrderId.Equals(salesOrderId)).ToList();

                    //update master data by its lines
                    salesOrder.Amount = lines.Sum(x => x.Amount);
                    salesOrder.SubTotal = lines.Sum(x => x.SubTotal);

                    salesOrder.Discount = lines.Sum(x => x.DiscountAmount);

                    salesOrder.Total = salesOrder.Freight + lines.Sum(x => x.Total);

                    _context.Update(salesOrder);

                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Add(CreateSalesOrderModel somodel)
        {
            var model = new CreateSalesOrderModel().Convert(somodel);            
            _context.SalesOrder.Add(model);
            _context.SaveChanges();
            this.UpdateSalesOrder(model.SalesOrderId);
        }

        public void Delete(int id)
        {
            var model = _context.SalesOrder.Find(id);
            if (model != null)
            {
                _context.SalesOrder.Remove(model);
                _context.SaveChanges();                
            }
        }
        private List<SalesOrderModel> ConvertModel2ModelList(List<InventoryRepository.Models.SalesOrder> modelList)
        {
            return modelList.Select(x => new SalesOrderModel(x)).ToList();
        }

        public PagedResult<SalesOrderModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<SalesOrderModel> vmlist = new List<SalesOrderModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.SalesOrder.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.SalesOrder.Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<SalesOrderModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }
        public IEnumerable<SalesOrderModel> GetALLNoPaging()
        {
            var model = _context.SalesOrder.ToList();
            var vmlist = ConvertModel2ModelList(model);
            return vmlist;
        }

        public SalesOrderModel GetById(int id)
        {
            var model = _context.SalesOrder.Where(x => x.SalesOrderId == id).FirstOrDefault();
            if (model == null)
                return null;          
            var vmodel = new SalesOrderModel(model);

            return vmodel;
        }

        public void Update(SalesOrderModel vmodel)
        {
            var model = _context.SalesOrder.Where(x => x.SalesOrderId == vmodel.SalesOrderId).FirstOrDefault();
            if (model != null)
            {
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
                _context.SalesOrder.Update(model);
                _context.SaveChanges();
            }
            //
        }
    }
}
