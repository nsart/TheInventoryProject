using InventoryRepository.Models.ViewModels.PurchaseOrderVM;
using InventoryRepository.Models.ViewModels.SalesOrderVM;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface IPurchaseOrderRepo
    {
        PagedResult<PurchaseOrderModel> GetAllPaged(int pageSize, int pageNumber);
        IEnumerable<PurchaseOrderModel> GetALLNoPaging();
        PurchaseOrderModel GetById(int id);
        void Add(CreatePurchaseOrderModel model);
        void Update(PurchaseOrderModel model);
        void Delete(int id);
    }
}
