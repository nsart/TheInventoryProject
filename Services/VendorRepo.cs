using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.PurchaseOrderVM;
using InventoryRepository.Models.ViewModels.VendorVM;
using InventoryRepository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public class VendorRepo : IVendorRepo
    {
        private ApplicationDBConext _context;

        public VendorRepo(ApplicationDBConext context)
        {
            _context = context;
        }
        private List<VendorModel> ConvertModel2ModelList(List<Vendor> modelList)
        {
            return modelList.Select(x => new VendorModel(x)).ToList();
        }
        public async Task AddAsync(CreateVendorModel vmodel)
        {
            var model = new CreateVendorModel().Convert(vmodel);
            _context.Vendor.Add(model);
            _context.SaveChangesAsync();
        }

        public void Add(CreateVendorModel vmodel)
        {
            var model = new CreateVendorModel().Convert(vmodel);
            _context.Vendor.Add(model);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var model = _context.Vendor.Find(id);
            if (model != null)
            {
                _context.Vendor.Remove(model);
                _context.SaveChanges();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var modelToDelete = await _context.Vendor.FindAsync(id);            
            if (modelToDelete != null)
            {
                _context.Vendor.Remove(modelToDelete);
                await _context.SaveChangesAsync();
            }
        }

        public IEnumerable<VendorModel> GetALLNoPaging()
        {
            var model = _context.Vendor.ToList();
            var vmlist = ConvertModel2ModelList(model);
            return vmlist;
        }

        public async Task<PagedResult<VendorModel>> GetAllPagedAsync(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<VendorModel> vmlist = new List<VendorModel>();
            try
            {
                //var count = await source.CountAsync();
                //var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = await _context.Vendor.OrderBy(m => m.VendorId).Skip(excludeRecords).Take(pageSize).ToListAsync();
                //var modelList = _context.Vendor.Skip(excludeRecords).Take(pageSize).ToList(); // - was for non async
                // Use the total count of all records, not just the current page
                totalCount = await _context.Vendor.CountAsync();

                //totalCount = _context.Vendor.Count();
                vmlist = ConvertModel2ModelList(modelList); // - was for non async
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<VendorModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public async Task<VendorModel> GetByIdAsync(int id)
        {
            var model = await _context.Vendor.Where(x => x.VendorId == id).FirstOrDefaultAsync();
            if (model == null)
                return null;
            return new VendorModel(model);
        }

        public VendorModel GetById(int id)
        {
            var model = _context.Vendor.Where(x => x.VendorId == id).FirstOrDefault();
            if (model == null)
                return null;
            var vmodel = new VendorModel(model);
            return vmodel;
        }

        public PagedResult<VendorModel> Search(string searching, int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<VendorModel> vmlist = new List<VendorModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.Vendor.Where(x => x.VendorName.Contains(searching)).Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.Vendor.Where(x => x.VendorName.Contains(searching)).Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<VendorModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }
        public async Task UpdateAsync(VendorModel vmodel)
        {
            var model = await _context.Vendor.Where(x => x.VendorId == vmodel.VendorId).FirstOrDefaultAsync();
            if (model != null)
            {
                model.VendorId = vmodel.VendorId;
                model.VendorName = vmodel.VendorName;
                model.Address = vmodel.Address;
                model.City = vmodel.City;
                model.State = vmodel.State;
                model.ZipCode = vmodel.ZipCode;
                model.Phone = vmodel.Phone;
                model.Email = vmodel.Email;
                model.ContactPerson = vmodel.ContactPerson;
            }
            await _context.SaveChangesAsync();
        }
        public void Update(VendorModel vmodel)
        {
            var model = _context.Vendor.Where(x => x.VendorId == vmodel.VendorId).FirstOrDefault();
            if (model != null)
            {

                model.VendorId = vmodel.VendorId;
                model.VendorName = vmodel.VendorName;
                model.Address = vmodel.Address;
                model.City = vmodel.City;
                model.State = vmodel.State;
                model.ZipCode = vmodel.ZipCode;
                model.Phone = vmodel.Phone;
                model.Email = vmodel.Email;
                model.ContactPerson = vmodel.ContactPerson;
            }
            _context.SaveChanges();
        }

        public PagedResult<VendorModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<VendorModel> vmlist = new List<VendorModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                var modelList = _context.Vendor.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = _context.PurchaseOrder.Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<VendorModel>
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
