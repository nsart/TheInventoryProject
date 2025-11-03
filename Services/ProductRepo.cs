using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.Extentions;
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
    public class ProductRepo : IProductRepo
    {
        private ApplicationDBConext _context;
        public ProductRepo(ApplicationDBConext context)
        {
            _context = context;
        }
        public void Add(CreateProductModel model)
        {
            var oneproduct = model.VMToModel();
            _context.Product.Add(oneproduct);
            _context.SaveChanges();
        }
        public void Update(ProductModel vmodel)
        {
            var model = _context.Product.Where(x => x.ProductId == vmodel.ProductId).FirstOrDefault();
            if (model != null)
            {
                model.ProductId = vmodel.ProductId;
                model.ProductName = vmodel.ProductName;
                model.ProductCode = vmodel.ProductCode;
                model.Description = vmodel.Description;
                model.Price = vmodel.Price;                
                model.BranchId = vmodel.BranchId;
                model.UnitOfMeasureId = model.UnitOfMeasureId;
            }
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var model = _context.Product.Where(x => x.ProductId == id).FirstOrDefault();
            if (model != null)
            {
                _context.Product.Remove(model);
            }
            _context.SaveChanges();
        }
        //other variation:
        //public ProductModel? GetById(int id)
        //{
        //    var model = _context.Product.Where(x => x.ProductId == id).FirstOrDefault();
        //    if (model == null)
        //        return null;
        //    // Assuming ProductModel has a constructor that accepts Product or a mapping method exists
        //    // If not, you need to implement a mapping from Product to ProductModel
        //    return new ProductModel
        //    {
        //        ProductId = model.ProductId,
        //        ProductName = model.ProductName,
        //        ProductCode = model.ProductCode,
        //        Description = model.Description,
        //        Price = model.Price,
        //        Count = model.Count,
        //        BranchId = model.BranchId,
        //        UnitOfMeasureId = model.UnitOfMeasureId
        //    };
        //}
        public ProductModel GetById(int id)
        {
            var model = _context.Product.Where(x => x.ProductId == id).FirstOrDefault();
            if (model == null)
                return null; // Fix CS0029 and CS8625: Return null directly as ProductModel is not nullable.            
            var vmodel = new ProductModel( model);

            return vmodel;
        }
        public async Task<PaginatedList<ProductListModel>> GetAll(int pageSize, int pageNumber)
        {
            var productList = _context.Product;
            var vmodel = productList.ModelToVM().AsQueryable();
            return await PaginatedList<ProductListModel>.CreateAsync(vmodel, pageNumber, pageSize);
        }

        private List<ProductModel> ConvertModel2ModelList(List<Product> modelList)
        {
            return modelList.Select(x => new ProductModel(x)).ToList();
        }
        public PagedResult<ProductModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<ProductModel> vmlist = new List<ProductModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.Product.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.Product.Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<ProductModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public IEnumerable<ProductModel> GetALLNoPaging()
        {
            var model = _context.Product.ToList();
            var vmlist = ConvertModel2ModelList(model);
            return vmlist;
        }
    }
}
