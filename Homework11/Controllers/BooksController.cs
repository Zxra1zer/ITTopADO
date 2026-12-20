using Homework11.Models;
using Microsoft.AspNetCore.Mvc;

namespace Homework11.Controllers;

public class BooksController : Controller
{
    [HttpGet("/Books/Index")]
    public IActionResult Index()
    {
        var model = new BookViewModel
        {
            Title = "ASP.NET Core в действии",
            Author = "Эндрю Лок",
            Year = 2023,
            Genre = "Веб-разработка",
            Description = "Практическое руководство по созданию современных веб-приложений, API и MVC-интерфейсов на платформе ASP.NET Core."
        };

        return View(model);
    }
}
