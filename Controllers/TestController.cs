using Microsoft.AspNetCore.Mvc;

namespace HModule.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Error()
        {
            throw new Exception("Test server error");
        }
    }
}