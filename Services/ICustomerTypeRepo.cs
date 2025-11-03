using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface ICustomerTypeRepo
    {
        Task<PaginatedList<CustomerTypeListModel>> GetAll(int pageSize, int pageNumber);
        PagedResult<CustomerTypeListModel> GetAllPaged(int pageSize, int pageNumber);
        void Add(CreateCustomerTypeModel model);
        void Update(CustomerTypeModel model);
        void Delete(int id);
        CustomerTypeModel GetById(int id);
        IEnumerable<CustomerTypeListModel> GetALLNoPaging();
        PagedResult<CustomerTypeListModel> Search(string searching, int pageSize, int pageNumber);
    }
}
