using InventoryRepository.Models.ViewModels.OrderVM;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface IOrderRepo
    {
        PagedResult<OrderModel> GetAllPaged(int pageSize, int pageNumber);
        void Add(CreateOrderModel model);
        void Update(OrderModel model);
        void Delete(int id);
        OrderModel GetById(int id);
    }
}
