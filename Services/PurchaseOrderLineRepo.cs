using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.PurchaseOLine;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public class PurchaseOrderLineRepo : IPurchaseOrderLineRepo
    {
        private ApplicationDBConext _context;

        public PurchaseOrderLineRepo(ApplicationDBConext context)
        {
            _context = context;
        }
        private PurchaseOrderLine Recalculate(PurchaseOrderLine purchaseOrderLine)
        {
            try
            {
                purchaseOrderLine.Amount = purchaseOrderLine.Quantity * purchaseOrderLine.Price;
                purchaseOrderLine.DiscountAmount = (purchaseOrderLine.DiscountPercentage * purchaseOrderLine.Amount) / 100;
                purchaseOrderLine.SubTotal = purchaseOrderLine.Amount - purchaseOrderLine.DiscountAmount;
                purchaseOrderLine.TaxAmount = (purchaseOrderLine.TaxPercentage * purchaseOrderLine.SubTotal) / 100;
                purchaseOrderLine.Total = purchaseOrderLine.SubTotal + purchaseOrderLine.TaxAmount;
            }
            catch (Exception)
            {

                throw;
            }
            return purchaseOrderLine;
        }

        private void UpdatePurchaseOrder(int purchaseOrderId)
        {
            try
            {
                // Remove the unnecessary instantiation and use var for type inference
                var purchaseOrder = _context.PurchaseOrder
                    .Where(x => x.PurchaseOrderId.Equals(purchaseOrderId))
                    .FirstOrDefault();

                if (purchaseOrder != null)
                {
                    var lines = _context.PurchaseOrderLine
                        .Where(x => x.PurchaseOrderId.Equals(purchaseOrderId))
                        .ToList();
                    if ((lines != null) && (lines.Count > 0))
                    {
                        purchaseOrder.Amount = lines.Sum(x => x.Amount);
                        purchaseOrder.SubTotal = lines.Sum(x => x.SubTotal);
                        purchaseOrder.Discount = lines.Sum(x => x.DiscountAmount);
                        purchaseOrder.Total = purchaseOrder.Freight + lines.Sum(x => x.Total);

                        _context.Update(purchaseOrder);
                        _context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private List<PurchaseOrderLineModel> ConvertModel2ModelList(List<PurchaseOrderLine> modelList)
        {
            return modelList.Select(x => new PurchaseOrderLineModel(x)).ToList();
        }
        public PagedResult<PurchaseOrderLineModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<PurchaseOrderLineModel> vmlist = new List<PurchaseOrderLineModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.PurchaseOrderLine.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.PurchaseOrderLine.Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<PurchaseOrderLineModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }        

        public void Add(CreatePurchaseOrderLineModel polmodel)
        {
            var model = new CreatePurchaseOrderLineModel().Convert(polmodel);
            model = Recalculate(model);
            _context.PurchaseOrderLine.Add(model);
            _context.SaveChanges();
            this.UpdatePurchaseOrder(model.PurchaseOrderId);
        }

        public void Update(PurchaseOrderLineModel vmodel)
        {
            var model = _context.PurchaseOrderLine.Where(x => x.PurchaseOrderLineId == vmodel.PurchaseOrderLineId).FirstOrDefault();
            if (model != null)
            {
                model.PurchaseOrderLineId = vmodel.PurchaseOrderLineId;
                model.PurchaseOrderId = vmodel.PurchaseOrderId;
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
                _context.PurchaseOrderLine.Update(model);
                _context.SaveChanges();
                this.UpdatePurchaseOrder(model.PurchaseOrderId);
            }
        }

        public void Delete(int id)
        {
            var model = _context.PurchaseOrderLine.Find(id);
            if (model != null)
            {
                _context.PurchaseOrderLine.Remove(model);
                _context.SaveChanges();
                this.UpdatePurchaseOrder(model.PurchaseOrderId);
            }
        }
        public PurchaseOrderLineModel GetById(int id)
        {
            var model = _context.PurchaseOrderLine.Where(x => x.PurchaseOrderLineId == id).FirstOrDefault();
            if (model == null)
                return null;
            var vmodel = new PurchaseOrderLineModel(model);

            return vmodel;
        }
    }
}
