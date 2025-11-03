using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public class SalesOrderLineRepo : ISalesOrderLineRepo
    {
        private ApplicationDBConext _context;

        public SalesOrderLineRepo(ApplicationDBConext context)
        {
            _context = context;
        }
        private void UpdateSalesOrder(int salesOrderId)
        {
            try
            {
                // Remove the unnecessary instantiation and use var for type inference
                var salesOrder = _context.SalesOrder
                    .Where(x => x.SalesOrderId.Equals(salesOrderId))
                    .FirstOrDefault();

                // salesOrder is of type InventoryRepository.Models.SalesOrder, which matches the context

                if (salesOrder != null)
                {
                    var lines = _context.SalesOrderLine
                        .Where(x => x.SalesOrderId.Equals(salesOrderId))
                        .ToList();
                    if ((lines != null)&&(lines.Count > 0))
                    {
                        salesOrder.Amount = lines.Sum(x => x.Amount);
                        salesOrder.SubTotal = lines.Sum(x => x.SubTotal);
                        salesOrder.Discount = lines.Sum(x => x.DiscountAmount);
                        salesOrder.Total = salesOrder.Freight + lines.Sum(x => x.Total);
                    
                    _context.Update(salesOrder);
                    _context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private SalesOrderLine Recalculate(SalesOrderLine salesOrderLine)
        {
            try
            {
                salesOrderLine.Amount = salesOrderLine.Quantity * salesOrderLine.Price;
                salesOrderLine.DiscountAmount = (salesOrderLine.DiscountPercentage * salesOrderLine.Amount) / 100;
                salesOrderLine.SubTotal = salesOrderLine.Amount - salesOrderLine.DiscountAmount;
                salesOrderLine.TaxAmount = (salesOrderLine.TaxPercentage * salesOrderLine.SubTotal) / 100;
                salesOrderLine.Total = salesOrderLine.SubTotal + salesOrderLine.TaxAmount;
            }
            catch (Exception)
            {

                throw;
            }
            return salesOrderLine;
        }

        public void Add(CreateSalesOrderLineModel solmodel)
        {
            var model = new CreateSalesOrderLineModel().Convert(solmodel);
            model = Recalculate(model);
            _context.SalesOrderLine.Add(model);
            _context.SaveChanges();
            this.UpdateSalesOrder(model.SalesOrderId);
        }

        public void Delete(int id)
        {
            var model = _context.SalesOrderLine.Find(id);
            if (model != null)
            {
                _context.SalesOrderLine.Remove(model);
                _context.SaveChanges();
                this.UpdateSalesOrder(model.SalesOrderId);
            }
        }
        private List<SalesOrderLineModel> ConvertModel2ModelList(List<SalesOrderLine> modelList)
        {
            return modelList.Select(x => new SalesOrderLineModel(x)).ToList();
        }
        public PagedResult<SalesOrderLineModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<SalesOrderLineModel> vmlist = new List<SalesOrderLineModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.SalesOrderLine.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.SalesOrderLine.Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<SalesOrderLineModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public void Update(SalesOrderLineModel vmodel)
        {
            var model = _context.SalesOrderLine.Where(x => x.SalesOrderLineId == vmodel.SalesOrderLineId).FirstOrDefault();
            if (model != null)
            {
                model.SalesOrderLineId = vmodel.SalesOrderLineId;
                model.SalesOrderId = vmodel.SalesOrderId;
                model.ProductId = vmodel.ProductId;
                model.Description = vmodel.Description;
                model.Quantity = vmodel.Quantity;
                model.Price = vmodel.Price;
                model.Amount = vmodel.Amount;
                model.DiscountPercentage = vmodel.DiscountPercentage;
                model.DiscountAmount = vmodel.DiscountAmount;
                model.SubTotal = vmodel.SubTotal;
                model.TaxPercentage = vmodel.TaxPercentage;
                model.TaxAmount = vmodel.TaxAmount;
                model.Total = vmodel.Total;
            
            model = this.Recalculate(model);
            _context.SalesOrderLine.Update(model);
            _context.SaveChanges();
            this.UpdateSalesOrder(model.SalesOrderId);
            }
        }

        public SalesOrderLineModel GetById(int id)
        {
            var model = _context.SalesOrderLine.Where(x => x.SalesOrderLineId == id).FirstOrDefault();
            if (model == null)
                return null; // Fix CS0029 and CS8625: Return null directly as ProductModel is not nullable.            
            var vmodel = new SalesOrderLineModel(model);

            return vmodel;
        }
    }
}
