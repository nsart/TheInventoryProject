using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.OrderVM;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryWebApp.Controllers
{
    public class OrderController : Controller
    {
        private ICustomerRepo _customerRepo;
        private IOrderRepo _orderRepo;

        public OrderController(ICustomerRepo customerRepo, IOrderRepo orderRepo)
        {
            _customerRepo = customerRepo;
            _orderRepo = orderRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1)
        {
            PagedResult<OrderModel> orders;
            orders = _orderRepo.GetAllPaged(pageSize, pageNumber);
            //if (!String.IsNullOrEmpty(searching))
            //{
            //    customers = _customerRepo.Search(searching, pageSize, pageNumber);
            //}
            return View(orders);
        }
        [HttpGet]
        public IActionResult Create()
        {

            ViewBag.customers = new SelectList(_customerRepo.GetALLNoPaging(), "CustomerId", "CustomerName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateOrderModel model)
        {
            if (ModelState.IsValid)
            {
                _orderRepo.Add(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var order = _orderRepo.GetById(id);
            ViewBag.customers = new SelectList(_customerRepo.GetALLNoPaging(), "CustomerId", "CustomerName", order.CustomerId);
            return View(order);
        }
        [HttpPost]
        public IActionResult Edit(OrderModel model)
        {
            if (ModelState.IsValid)
            {
                _orderRepo.Update(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _orderRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
