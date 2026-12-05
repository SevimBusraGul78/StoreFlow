using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;
using StoreFlow.Entities;

namespace StoreFlow.Controllers
{
    public class ToDoController : Controller
    {
        private readonly StoreContext _context;

        public ToDoController(StoreContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            return View();
        }
        [HttpGet]
        public IActionResult CreateToDo()
        {
            var todos = new List<Todo>
    {
        new Todo { Description = "Mail gönder", Status = true, Priority = "Birincil" },
        new Todo { Description = "Rapor hazırla", Status = true, Priority = "İkincil" },
        new Todo { Description = "Toplantıya katıl", Status = false, Priority = "Birincil" }
    };

            _context.Todos.AddRange(todos);
            _context.SaveChanges();

            return View();
        }
        public IActionResult TodoAggreagatePriority()
        {
            var priorityFirstlyTodo = _context.Todos
                .Where(x => x.Priority == "Birincil")
                .OrderBy(x => x.TodoID)
                .Select(y => new { y.Description, y.Status })   // açıklama + durum
                .ToList();

            ViewBag.count = priorityFirstlyTodo.Count;

            if (priorityFirstlyTodo.Count == 0)   // liste boşsa Aggregate hata verir
            {
                ViewBag.results = "<div class='todo-empty'>Birincil öncelikli görev yok.</div>";
                return View();
            }

            string result = priorityFirstlyTodo
                .Select((x, i) =>
                    $"<div class='todo-row'>" +
                        $"<span class='todo-num'>{i + 1}</span>" +
                        $"<span class='todo-text'>{System.Net.WebUtility.HtmlEncode(x.Description)}</span>" +
                        (x.Status
                            ? "<span class='todo-pill done'>Tamamlandı</span>"
                            : "<span class='todo-pill wait'>Bekliyor</span>") +
                    $"</div>")
                .Aggregate((acc, row) => acc + row);

            ViewBag.results = result;
            return View();
        }
        public IActionResult IncompleteTask()
        {
            var values = _context.Todos
                .Where(x => !x.Status)
                .Select(y => y.Description)
                .ToList()
                .Prepend("Gün başında tüm görevleri unutmayın")
                .ToList();
            return View(values);  
        }
        public IActionResult TodoChunk()
        {
            var values = _context.Todos 
                .Where(x => !x.Status)
                .ToList()
                .Chunk(2)
                .ToList();  
            return View(values);    
        }
        public IActionResult TodoConcat()
        {
            var values = _context.Todos
                        .Where(x => x.Priority=="Birincil")
                        .ToList()
                        .Concat(
                          _context.Todos.Where(y=>y.Priority=="İkincil").ToList()
                          )
                        .ToList();
            return View(values);
        }
        public IActionResult TodoUnion()
        {
            var values = _context.Todos.Where(x => x.Priority == "Birincil").ToList();
            var values2 = _context.Todos.Where(x => x.Priority == "İkincil").ToList();
            var result=values.UnionBy(values2,x=>x.Description).ToList();
            return View(result);        
        }
    }
}