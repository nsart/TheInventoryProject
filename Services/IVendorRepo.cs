using InventoryRepository.Models.ViewModels.VendorVM;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface IVendorRepo
    {
        PagedResult<VendorModel> GetAllPaged(int pageSize, int pageNumber);
        Task<PagedResult<VendorModel>> GetAllPagedAsync(int pageSize, int pageNumber);
        void Add(CreateVendorModel model);
        Task AddAsync(CreateVendorModel model);
        Task UpdateAsync(VendorModel model);
        void Update(VendorModel vmodel);
        Task DeleteAsync(int id);
        void Delete(int id);
        Task<VendorModel> GetByIdAsync(int id);
        VendorModel GetById(int id);
        PagedResult<VendorModel> Search(string searching, int pageSize, int pageNumber);
        IEnumerable<VendorModel> GetALLNoPaging();
    }
}
