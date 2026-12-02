using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;
using StoreFlow.Entities;

namespace StoreFlow.Controllers
{
    public class CustomerController : Controller
    {
        private readonly StoreContext _context;

        public CustomerController(StoreContext context)
        {
            _context = context;
        }

        public IActionResult CustomerListOrderByCustomerName()
        {
            var values = _context.Customers.OrderBy(x=>x.CustomerName).ToList();
                 
            return View(values);
        }

        public IActionResult CustomerListOrderByDescBalance()
        {
            var values=_context.Customers.OrderByDescending(x=>x.CustomerBalance).ToList();
            return View(values);    
        }

        [HttpGet]
        public IActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCustomer(Customer customer)
        {
            // Müşteri adı boş gönderilirse kaydetmeden formu geri göster
            if (string.IsNullOrWhiteSpace(customer.CustomerName))
            {
                return View(customer);
            }

            _context.Customers.Add(customer);
            _context.SaveChanges();
            return RedirectToAction("CustomerList");
        }

        public IActionResult DeleteCustomer(int id)
        {
            var value = _context.Customers.Find(id);

            // Böyle bir müşteri yoksa hata vermeden listeye dön
            if (value == null)
            {
                return RedirectToAction("CustomerList");
            }

            _context.Customers.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("CustomerList");
        }

        [HttpGet]
        public IActionResult UpdateCustomer(int id)
        {
            var value = _context.Customers.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateCustomer(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
            return RedirectToAction("CustomerList");
        }
    }
}