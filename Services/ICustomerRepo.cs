using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface ICustomerRepo
    {
        PagedResult<CustomerModel> GetAllPaged(int pageSize, int pageNumber);
        void Add(CreateCustomerModel model);
        void Update(CustomerModel model);
        void Delete(int id);
        CustomerModel GetById(int id);
        PagedResult<CustomerModel> Search(string searching, int pageSize, int pageNumber);
        IEnumerable<CustomerListModel> GetALLNoPaging();
    }
}
