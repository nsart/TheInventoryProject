using InventoryRepository;
using InventoryRepository.Models.ViewModels.PurchaseOrderVM;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public class PurchaseOrderRepo : IPurchaseOrderRepo
    {
        private ApplicationDBConext _context;

        public PurchaseOrderRepo(ApplicationDBConext context)
        {
            _context = context;
        }

        private void UpdatePurchaseOrder(int purchaseOrderId)
        {
            try
            {

                var purchaseOrder = _context.PurchaseOrder
                    .Where(x => x.PurchaseOrderId.Equals(purchaseOrderId))
                    .FirstOrDefault();

                if (purchaseOrder != null)
                {
                    var lines = _context.PurchaseOrderLine.Where(x => x.PurchaseOrderId.Equals(purchaseOrderId)).ToList();

                    //update master data by its lines
                    purchaseOrder.Amount = lines.Sum(x => x.Amount);
                    purchaseOrder.SubTotal = lines.Sum(x => x.SubTotal);

                    purchaseOrder.Discount = lines.Sum(x => x.DiscountAmount);

                    purchaseOrder.Total = purchaseOrder.Freight + lines.Sum(x => x.Total);

                    _context.Update(purchaseOrder);

                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void Add(CreatePurchaseOrderModel pomodel)
        {
            var model = new CreatePurchaseOrderModel().Convert(pomodel);
            _context.PurchaseOrder.Add(model);
            _context.SaveChanges();
            this.UpdatePurchaseOrder(model.PurchaseOrderId);
        }

        public void Delete(int id)
        {
            var model = _context.PurchaseOrder.Find(id);
            if (model != null)
            {
                _context.PurchaseOrder.Remove(model);
                _context.SaveChanges();
            }
        }
        private List<PurchaseOrderModel> ConvertModel2ModelList(List<InventoryRepository.Models.PurchaseOrder> modelList)
        {
            return modelList.Select(x => new PurchaseOrderModel(x)).ToList();
        }

        public IEnumerable<PurchaseOrderModel> GetALLNoPaging()
        {
            var model = _context.PurchaseOrder.ToList();
            var vmlist = ConvertModel2ModelList(model);
            return vmlist;
        }

        public PagedResult<PurchaseOrderModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<PurchaseOrderModel> vmlist = new List<PurchaseOrderModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.PurchaseOrder.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.PurchaseOrder.Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<PurchaseOrderModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public PurchaseOrderModel GetById(int id)
        {
            var model = _context.PurchaseOrder.Where(x => x.PurchaseOrderId == id).FirstOrDefault();
            if (model == null)
                return null;
            var vmodel = new PurchaseOrderModel(model);

            return vmodel;
        }

        public void Update(PurchaseOrderModel vmodel)
        {
            var model = _context.PurchaseOrder.Where(x => x.PurchaseOrderId == vmodel.PurchaseOrderId).FirstOrDefault();
            if (model != null)
            {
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
                _context.PurchaseOrder.Update(model);
                _context.SaveChanges();
            }
        }
    }
}
