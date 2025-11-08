using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Auth_With_ASPNETCore.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Auth_With_ASPNETCore.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    //Added Start
    [Authorize]
    public IActionResult Secured()
    {
        return View();
    }
    [Authorize(Roles = "Admin,TeamLead,Dev")]
    public IActionResult AfterLogin()
    {
        return View();
    }
    [HttpGet]
    public IActionResult Login(string ReturnUrl)
    {
        ViewBag.ReturnUrl = ReturnUrl;
        return View();
    }
    [HttpPost("Home/Login")]
    public IActionResult Verify(string username, string userpassword, string ReturnUrl)
    {
        if (username == "qasim" && userpassword == "qasim")
        {
            //Claim=>It means how much details you want to get
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, username));
            claims.Add(new Claim(ClaimTypes.Name, username));

            //adding roles only
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            claims.Add(new Claim(ClaimTypes.Role, "TeamLead"));
            claims.Add(new Claim(ClaimTypes.Role, "Dev"));

            //ClaimIdentity=>It means which way(medium) you want to login.how to recognising(with the help of Id,name, photo or other way)(aadhar, Cookies or JWT Token)
            ClaimsIdentity identity = new ClaimsIdentity(claims, "Cookies");

            //ClaimPrincipla=>it means which user you want to login
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            HttpContext.SignInAsync(principal);

            return Redirect(ReturnUrl);
        }
        return BadRequest();
    }

    [HttpGet]
    public IActionResult LogOut(string ReturnUrl)
    {
        HttpContext.SignOutAsync();
        if (ReturnUrl != null)
            return Redirect(ReturnUrl);
        return Redirect("/Home/Secured");
    }
    //Added End

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
