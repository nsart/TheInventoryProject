using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.OrderVM;
using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface ISalesOrderLineRepo
    {
        PagedResult<SalesOrderLineModel> GetAllPaged(int pageSize, int pageNumber);
        SalesOrderLineModel GetById(int id);
        void Add(CreateSalesOrderLineModel model);
        void Update(SalesOrderLineModel model);
        void Delete(int id);
    }
}
