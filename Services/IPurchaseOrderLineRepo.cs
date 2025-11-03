using InventoryRepository.Models.ViewModels.PurchaseOLine;
using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface IPurchaseOrderLineRepo
    {
        PagedResult<PurchaseOrderLineModel> GetAllPaged(int pageSize, int pageNumber);
        PurchaseOrderLineModel GetById(int id);
        void Add(CreatePurchaseOrderLineModel model);
        void Update(PurchaseOrderLineModel model);
        void Delete(int id);
    }
}
