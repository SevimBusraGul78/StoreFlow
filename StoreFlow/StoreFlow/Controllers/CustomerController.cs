using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;
using StoreFlow.Entities;
using StoreFlow.Models;
using System.Linq;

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
        public IActionResult CustomerGetByCity(string city)
        {
            // Sayfa ilk açıldığında city boş gelir, o zaman mesaj gösterme
            if (!string.IsNullOrEmpty(city))
            {
                int count = _context.Customers.Count(x => x.CustomerCity == city);
                if (count > 0)
                {
                    ViewBag.message = $"{city} şehrinde toplam {count} tane müşteri var";
                }
                else
                {
                    ViewBag.message = $"{city} şehrinde hiç müşteri yok";
                }
            }
            return View();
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
        public IActionResult CustomerListByCity()
        {
            var groupedCustomers = _context.Customers.ToList().GroupBy(c => c.CustomerCity).ToList();
            return View(groupedCustomers);
        }
        public IActionResult CustomersByCityCount()
        {
            var query = from c in _context.Customers
                        group c by c.CustomerCity into cityGroup
                        select new CustomerCityGroup
                        {
                            City = cityGroup.Key,
                            CustomerCount = cityGroup.Count()

                        };
            var model=query.ToList();   
            return View(model); 
        }
        public IActionResult CustomerCityList()
        {
            var values = _context.Customers.Select(x => x.CustomerCity).Distinct().ToList();
            return View(values);        
        }
       public IActionResult ParallelCustomers()
        {
            var customers=_context.Customers.ToList();
            var result = customers
                .AsParallel()
                .Where(c=>c.CustomerCity.StartsWith("A",StringComparison.OrdinalIgnoreCase))
                .ToList();  
            return View(result);    
        }
        public IActionResult CustomerListExceptCityİstanbul()
        {
            var allCustomers = _context.Customers.ToList();
            var customersListInIstanbul = _context.Customers
                .Where(x => x.CustomerCity == "İstanbul")
                .Select(c=>c.CustomerCity)
                .ToList();
            var result = allCustomers.ExceptBy(customersListInIstanbul,c=>c.CustomerCity).ToList();

            return View(result);
        }
        public ActionResult CustomerListWithDefaultIfEmpty()
        {
            var customers = _context.Customers.Where(x => x.CustomerCity == "Batman").ToList().DefaultIfEmpty(new Customer
            {
                CustomerId = 0,
                CustomerName = "Kayıt Yok",
                CustomerSurname = "-------",
                CustomerCity = "Ankara",
            }).ToList();
            return View(customers);
        }
        public IActionResult CustomerIntersectByCity()
        {
            var cityValues1 = _context.Customers.Where(x => x.CustomerCity == "İstanbul").Select(y => y.CustomerName + " " + y.CustomerSurname).ToList();
            var cityValues2 = _context.Customers.Where(x => x.CustomerCity == "Ankara").Select(y => y.CustomerName + " " + y.CustomerSurname).ToList();
            
            var intersevtValues=cityValues1.Intersect(cityValues2).ToList();
            return View(intersevtValues);
        }

    }
}