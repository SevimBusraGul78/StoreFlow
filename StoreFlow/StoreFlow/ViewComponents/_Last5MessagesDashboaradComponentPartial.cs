using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;

namespace StoreFlow.ViewComponents
{
    public class _Last5MessagesDashboaradComponentPartial:ViewComponent
    {
        private readonly StoreContext _context;

        public _Last5MessagesDashboaradComponentPartial(StoreContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {    
            var values=_context.Messages.OrderBy(x=>x.MessageId).ToList().TakeLast(5).ToList();  
            return View(values);  
        }
    }
}
