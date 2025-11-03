using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.SalesOrderVM;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface ISalesOrderRepo
    {
        PagedResult<SalesOrderModel> GetAllPaged(int pageSize, int pageNumber);
        IEnumerable<SalesOrderModel> GetALLNoPaging();
        SalesOrderModel GetById(int id);
        void Add(CreateSalesOrderModel model);
        void Update(SalesOrderModel model);
        void Delete(int id);
    }
}
