using InventoryRepository;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.Extentions;
using InventoryRepository.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryRepository.Models;

namespace InventoryServices
{
    public class CustomerTypeRepo : ICustomerTypeRepo
    {
        private ApplicationDBConext _context;
        public CustomerTypeRepo(ApplicationDBConext context)
        {
            _context = context;
        }
        public void Add(CreateCustomerTypeModel customermodel)
        {
            var model = new CreateCustomerTypeModel().Convert(customermodel);
            //var model = customermodel.VMToModel() ;
            _context.CustomerType.Add(model);
            _context.SaveChanges();
            //throw new NotImplementedException();
        }
        public void Delete(int id)
        {
            //var model = _context.CustomerType.Where(x => x.CustomerTypeId == id).FirstOrDefault();
            var model = _context.CustomerType.Find(id);
            if (model != null)
            {
                _context.CustomerType.Remove(model);
                _context.SaveChanges();
            }
            //throw new NotImplementedException();
        }
        public CustomerTypeModel GetById(int id)
        {
            var model = _context.CustomerType.Find(id);
            if (model == null)
                return null;
            var vmodel = new CustomerTypeModel(model);
            return vmodel;
        }
        public void Update(CustomerTypeModel model)
        {
            var vmodel = _context.CustomerType.Where(x => x.CustomerTypeId == model.CustomerTypeId).FirstOrDefault();
            if (vmodel != null)
            {
                vmodel.CustomerTypeId = model.CustomerTypeId;
                vmodel.CustomerTypeName = model.CustomerTypeName;
                vmodel.Description = model.Description;
            }
            _context.SaveChanges();
        }
        private List<CustomerTypeListModel> ConvertModelToModelList(List<CustomerType> modelList)
        {
            // Assuming CustomerTypeListModel has a constructor that accepts CustomerType or a similar mapping is available.
            return modelList.Select(x => new CustomerTypeListModel(x)).ToList();
        }
        public async Task<PaginatedList<CustomerTypeListModel>> GetAll(int pageSize, int pageNumber)
        {
            //throw new NotImplementedException();
            var cystomertypeList = _context.CustomerType;
            var vmodel = cystomertypeList.ModelToVM().AsQueryable();
            return await PaginatedList<CustomerTypeListModel>.CreateAsync(vmodel, pageNumber, pageSize);
        }

        public PagedResult<CustomerTypeListModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<CustomerTypeListModel> vmlist = new List<CustomerTypeListModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.CustomerType.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.CustomerType.Count();
                vmlist = ConvertModelToModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<CustomerTypeListModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public IEnumerable<CustomerTypeListModel> GetALLNoPaging()
        {
            var model = _context.CustomerType.ToList();
            var vmlist = ConvertModelToModelList(model);
            return vmlist;
        }

        public PagedResult<CustomerTypeListModel> Search(string searching, int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<CustomerTypeListModel> vmlist = new List<CustomerTypeListModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.CustomerType.Where(x=>x.CustomerTypeName.Contains(searching)).Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.CustomerType.Where(x => x.CustomerTypeName.Contains(searching)).Count();
                vmlist = ConvertModelToModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<CustomerTypeListModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }
    }
}
