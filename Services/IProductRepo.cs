using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface IProductRepo
    {
        Task<PaginatedList<ProductListModel>> GetAll(int pageSize, int pageNumber);
        PagedResult<ProductModel> GetAllPaged(int pageSize, int pageNumber);
        IEnumerable<ProductModel> GetALLNoPaging();
        void Add(CreateProductModel model);
        void Update(ProductModel model);
        void Delete(int id);
        ProductModel GetById(int id);
    }
}
