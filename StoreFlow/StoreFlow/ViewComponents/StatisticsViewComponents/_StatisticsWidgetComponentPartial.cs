using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using StoreFlow.Context;
using System.Linq;

namespace StoreFlow.ViewComponents.StatisticsViewComponents
{
    public class _StatisticsWidgetComponentPartial:ViewComponent
    {
        private readonly StoreContext _context;
        public _StatisticsWidgetComponentPartial(StoreContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.categoryCount = _context.Categories.Count();

            // (decimal?) dönüşümü: ürün tablosu boşsa hata yerine 0 gelsin
            decimal maxPrice = _context.Products.Max(x => (decimal?)x.ProductPrice) ?? 0;
            decimal minPrice = _context.Products.Min(x => (decimal?)x.ProductPrice) ?? 0;

            ViewBag.productMaxPrice = maxPrice;
            ViewBag.productMinPrice = minPrice;

            ViewBag.productMaxPriceProductName = _context.Products
                .Where(x => x.ProductPrice == maxPrice)
                .Select(z => z.ProductName)
                .FirstOrDefault();

            ViewBag.productMinPriceProductName = _context.Products
                .Where(x => x.ProductPrice == minPrice)
                .Select(z => z.ProductName)
                .FirstOrDefault();

            ViewBag.totalSumProductStock = _context.Products.Sum(x => x.ProductStock);
            ViewBag.averageProductStock = _context.Products.Average(x => (decimal?)x.ProductStock) ?? 0;
            ViewBag.averageProductPrice = _context.Products.Average(x => (decimal?)x.ProductPrice) ?? 0;

            ViewBag.biggerPriceThen100ProductCount = _context.Products.Where(x => x.ProductPrice > 1000).Count();
            ViewBag.getIDIs4ProductName=_context.Products.Where(x=>x.ProductId==4).Select(y=>y.ProductName).FirstOrDefault();
            ViewBag.stockCountBigger50andSmaller100ProductCount = _context.Products.Where(x => x.ProductStock > 50 && x.ProductStock < 100).Count();

            return View();  
        }
    }
}
