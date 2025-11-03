using InventoryRepository;
using InventoryRepository.Models.Extentions;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryRepository.Models;

namespace InventoryServices
{
    public class CustomerRepo : ICustomerRepo
    {
        private ApplicationDBConext _context;
        public CustomerRepo(ApplicationDBConext context)
        {
            _context = context;
        }
        private List<CustomerListModel> ConvertModelToModelList(List<Customer> modelList)
        {
            return modelList.Select(x => new CustomerListModel(x)).ToList();
        }
        private List<CustomerModel> ConvertModel2ModelList(List<Customer> modelList)
        {
            return modelList.Select(x => new CustomerModel(x)).ToList();
        }

        public void Add(CreateCustomerModel customermodel)
        {
            var model = new CreateCustomerModel().Convert(customermodel);
            _context.Customer.Add(model);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var model = _context.Customer.Find(id);
            if (model != null)
            {
                _context.Customer.Remove(model);
                _context.SaveChanges();
            }
        }

        public PagedResult<CustomerModel> GetAllPaged(int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<CustomerModel> vmlist = new List<CustomerModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                //var modelList = (from c in _context.Customer join ct in _context.CustomerType on c.CustomerTypeId equals ct.CustomerTypeId select c).Skip(excludeRecords).Take(pageSize).ToList();
                var modelList = _context.Customer.Skip(excludeRecords).Take(pageSize).ToList();
                // Use the total count of all records, not just the current page
                totalCount = (from c in _context.Customer join ct in _context.CustomerType on c.CustomerTypeId equals ct.CustomerTypeId select c).Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<CustomerModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }
        public IEnumerable<CustomerListModel> GetALLNoPaging()
        {
            var model = _context.Customer.ToList();
            var vmlist = ConvertModelToModelList(model);
            return vmlist;
        }

        public CustomerModel GetById(int id)
        {
            var model = _context.Customer.Include(x => x.CustomerType).Where(x => x.CustomerId == id).FirstOrDefault();
            if (model == null)
                return null;
            var vmodel = new CustomerModel(model);
            return vmodel;
        }

        public void Update(CustomerModel vmodel)
        {
            var model = _context.Customer.Where(x => x.CustomerId == vmodel.CustomerId).FirstOrDefault();
            if (model != null)
            {
                
                model.CustomerName = vmodel.CustomerName;
                model.CustomerTypeId = vmodel.CustomerTypeId;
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
        public PagedResult<CustomerModel> Search(string searching, int pageSize, int pageNumber)
        {
            int totalCount = 0;
            List<CustomerModel> vmlist = new List<CustomerModel>();
            try
            {
                int excludeRecords = ((pageSize * pageNumber) - pageSize);
                //var modelList = _context.CustomerType.Where(x => x.CustomerTypeName.Contains(searching)).Skip(excludeRecords).Take(pageSize).ToList();
                var modelList = (from c in _context.Customer join ct in _context.CustomerType on c.CustomerTypeId equals ct.CustomerTypeId select c).Where(x => x.CustomerName.Contains(searching)).Skip(excludeRecords).Take(pageSize).ToList();
                //// Use the total count of all records, not just the current page
                totalCount = (from c in _context.Customer join ct in _context.CustomerType on c.CustomerTypeId equals ct.CustomerTypeId select c).Where(x => x.CustomerName.Contains(searching)).Count();
                //totalCount = _context.Customer.Where(x => x.CustomerName.Contains(searching)).Count();
                vmlist = ConvertModel2ModelList(modelList);
            }
            catch (Exception)
            {
                throw;
            }
            var result = new PagedResult<CustomerModel>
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
