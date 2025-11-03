using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;

namespace InventoryWebApp.Controllers
{
    public class ProductController : Controller
    {
        private IProductRepo _productrepo;
        public ProductController(IProductRepo productrepo)
        {
            _productrepo = productrepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageSize = 10, int pageNumber = 1)
        {
            //var products = await _productrepo.GetAll(pageSize, pageNumber);
            //return View(products);
            PagedResult<ProductModel> products;
            products = _productrepo.GetAllPaged(pageSize, pageNumber);

            //if (!String.IsNullOrEmpty(searching))
            //{
            //    products = _productrepo.Search(searching, pageSize, pageNumber);
            //}
            ViewBag.PageNumber = pageNumber;
            return View(products);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateProductModel model)
        {
            if (ModelState.IsValid)
            {
                _productrepo.Add(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _productrepo.GetById(id);
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit([FromForm]ProductModel model)
        {
            if (ModelState.IsValid)
            {
                _productrepo.Update(model);
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _productrepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
