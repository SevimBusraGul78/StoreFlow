using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;

namespace StoreFlow.ViewComponents.RightSideBarComponents
{
    public class _RightSideBarMessageComponentPartial:ViewComponent 
    {
        private readonly StoreContext _context;

        public _RightSideBarMessageComponentPartial(StoreContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {   
           var values=_context.Messages.Where(x=>x.IsRead == false).ToList();   
            return View(values);  
        }
    }
}
