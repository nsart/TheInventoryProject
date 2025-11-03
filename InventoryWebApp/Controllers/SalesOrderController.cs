using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Models.ViewModels.SalesOrderVM;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryWebApp.Controllers
{
    public class SalesOrderController : Controller
    {
        private ISalesOrderRepo _salesOrderRepo;
        private ICustomerRepo _customerRepo;


        public SalesOrderController(ISalesOrderRepo salesOrderRepo, ICustomerRepo customerRepo)
        {
            _salesOrderRepo = salesOrderRepo;
            _customerRepo = customerRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1)
        {
            PagedResult<SalesOrderModel> models;
            models = _salesOrderRepo.GetAllPaged(pageSize, pageNumber);

            return View(models);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.customers = new SelectList(_customerRepo.GetALLNoPaging(), "CustomerId", "CustomerName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateSalesOrderModel model)
        {
            if (ModelState.IsValid)
            {
                _salesOrderRepo.Add(model);
                return RedirectToAction("Index");
            }
            ViewBag.customers = new SelectList(_customerRepo.GetALLNoPaging(), "CustomerId", "CustomerName");
            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _salesOrderRepo.GetById(id);
            ViewBag.customers = new SelectList(_customerRepo.GetALLNoPaging(), "CustomerId", "CustomerName",model.CustomerId);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(SalesOrderModel model)
        {
            if (ModelState.IsValid)
            {
                _salesOrderRepo.Update(model);
                return RedirectToAction("Index");
            }
            ViewBag.customers = new SelectList(_customerRepo.GetALLNoPaging(), "CustomerId", "CustomerName", model.CustomerId);
            return View(model);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _salesOrderRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
