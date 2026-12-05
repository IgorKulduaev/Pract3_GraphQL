using Microsoft.AspNetCore.Mvc;

namespace ConstructionCompany.Controllers;
public class HomeController : Controller {
    public IActionResult Index() => View();
}
