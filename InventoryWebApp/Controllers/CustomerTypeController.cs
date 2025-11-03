using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;

namespace InventoryWebApp.Controllers
{
    public class CustomerTypeController : Controller
    {
        private ICustomerTypeRepo _customerTypeRepo;

        public CustomerTypeController(ICustomerTypeRepo customerTypeRepo)
        {
            _customerTypeRepo = customerTypeRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1, string? searching=null)
        {
            PagedResult<CustomerTypeListModel> customerTypes;
            customerTypes = _customerTypeRepo.GetAllPaged(pageSize, pageNumber);
            if(!String.IsNullOrEmpty(searching))
            {
                customerTypes = _customerTypeRepo.Search(searching, pageSize, pageNumber);
            }
            return View(customerTypes);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateCustomerTypeModel model)
        {
            if (ModelState.IsValid)
            {
                _customerTypeRepo.Add(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _customerTypeRepo.GetById(id);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(CustomerTypeModel model)
        {
            if (ModelState.IsValid)
            {
                _customerTypeRepo.Update(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _customerTypeRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
