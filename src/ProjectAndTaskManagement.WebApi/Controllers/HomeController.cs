using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ProjectAndTaskManagement.WebApi.Controllers;

public class HomeController : Controller
{
    [HttpGet("/")]
    [SwaggerIgnore]
    public ActionResult Index()
    {
        return Redirect("~/swagger");
    }
}