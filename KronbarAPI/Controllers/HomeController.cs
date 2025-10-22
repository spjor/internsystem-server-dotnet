using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KronbarAPI.Controllers;

public class HomeController : Controller
{
    
    //[Authorize]
    [HttpGet]
    [Route("/")]
    public IActionResult status()
    {
        return Ok(new {status = "online"});
    }
}