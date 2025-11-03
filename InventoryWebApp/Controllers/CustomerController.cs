using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryWebApp.Controllers
{
    public class CustomerController : Controller
    {
        private ICustomerRepo _customerRepo;
        private ICustomerTypeRepo _customerTypeRepo;

        public CustomerController(ICustomerRepo customerRepo, ICustomerTypeRepo customerTypeRepo)
        {
            _customerRepo = customerRepo;
            _customerTypeRepo = customerTypeRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1, string? searching = null)
        {
            PagedResult<CustomerModel> customers;
            customers = _customerRepo.GetAllPaged(pageSize, pageNumber);
            //var customers = _customerRepo.GetAllPaged(pageSize, pageNumber);
            if (!String.IsNullOrEmpty(searching))
            {
                customers = _customerRepo.Search(searching, pageSize, pageNumber);
            }
            return View(customers);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.customerTypes = new SelectList(_customerTypeRepo.GetALLNoPaging(), "CustomerTypeId", "CustomerTypeName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateCustomerModel model)
        {
            if (ModelState.IsValid)
            {
                _customerRepo.Add(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = _customerRepo.GetById(id);
            ViewBag.customerTypes = new SelectList(_customerTypeRepo.GetALLNoPaging(), "CustomerTypeId", "CustomerTypeName", customer.CustomerTypeId);
            return View(customer);
        }
        [HttpPost]
        public IActionResult Edit(CustomerModel model)
        {
            if (ModelState.IsValid)
            {
                _customerRepo.Update(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _customerRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
