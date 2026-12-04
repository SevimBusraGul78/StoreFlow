using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using StoreFlow.Context;
using StoreFlow.Entities;


namespace StoreFlow.Controllers
{
    public class OrderController : Controller
    {
        private readonly StoreContext _context;

        public OrderController(StoreContext context)
        {
            _context = context;
        }
        public IActionResult AllStockSmallerThan5()
        {
            bool orderStockCount = _context.Orders.All(x => x.OrderCount <= 5);
            if (orderStockCount)
            {
                ViewBag.v = "Tüm Siparişler 5 adetten küçüktür";
            }
            else
            {
                ViewBag.v = "Tüm Siparişler 5 adetten küçük değildir  ";
            }
            return View();
        }
        public IActionResult OrderListByStatus(string status)
        {
            // Sayfa ilk açıldığında status boşsa tüm siparişleri göster
            if (string.IsNullOrEmpty(status))
            {
                var allValues = _context.Orders.ToList();
                return View(allValues);
            }

            var values = _context.Orders.Where(x => x.Status.Contains(status)).ToList();
            if (!values.Any())
            {
                ViewBag.v = "Bu Status ile ilgili veri bulunamadı";
            }
            return View(values);
        }
        public IActionResult OrderListSearch(string name, string filterType)
        {
            if (filterType == "start")
            {
                var values = _context.Orders.Where(x => x.Status.StartsWith(name)).ToList();
                return View(values);
            }
            else if (filterType == "end")
            {
                var values = _context.Orders.Where(x => x.Status.EndsWith(name)).ToList();
                return View(values);

            }
            var orderValues = _context.Orders.ToList();   // V büyük
            return View(orderValues);
        }
        [ActionName("OrderListAsync")]
        public async Task<IActionResult> OrderListAsync()
        {
            var values = await _context.Orders.Include(x => x.Product).Include(y => y.Customer).ToListAsync();
            return View(values);

        }
        [HttpGet]
        public async Task<IActionResult> CreateOrder()
        {
            var products = await _context.Products.Select(p => new SelectListItem
            {
                Value = p.ProductId.ToString(),
                Text = p.ProductName
            }).ToListAsync();
            ViewBag.products = products;


            var customers = await _context.Customers.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),
                Text = c.CustomerName + " " + c.CustomerSurname
            }).ToListAsync();
            ViewBag.customers = customers;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            order.Status = "Sipariş Alındı";
            order.OrderDate = DateTime.Now;
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return RedirectToAction("OrderListAsync");
        }
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var value = await _context.Orders.FindAsync(id);
            _context.Orders.Remove(value);
            await _context.SaveChangesAsync();
            return RedirectToAction("OrderListAsync");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateOrder(int id)
        {
            {
                var products = await _context.Products.Select(p => new SelectListItem
                {
                    Value = p.ProductId.ToString(),
                    Text = p.ProductName
                }).ToListAsync();
                ViewBag.products = products;


                var customers = await _context.Customers.Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = c.CustomerName + " " + c.CustomerSurname
                }).ToListAsync();
                ViewBag.customers = customers;

                var value = await _context.Orders.FindAsync(id);
                return View(value);
            }

        }
        [HttpPost]
            public async Task<IActionResult> UpdateOrder(Order order)
            {
                _context.Orders.Update(order);  
                await _context.SaveChangesAsync();
                return RedirectToAction("OrderListAsync");
            }



    } }