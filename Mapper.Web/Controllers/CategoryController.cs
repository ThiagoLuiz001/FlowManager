using Microsoft.AspNetCore.Mvc;

namespace Mapper.Web.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
