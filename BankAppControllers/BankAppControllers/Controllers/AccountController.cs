using BankAppControllers.Model;
using Microsoft.AspNetCore.Mvc;

namespace BankAppControllers.Controllers
{
    public class AccountController : Controller
    {
        BankAccount account = new BankAccount()
        {
            accountNumber = "1001",
            accountHolderName = "John Doe",
            balance = 5000
        };
        [Route("/")]
        public IActionResult Index()
        {
            HttpContext.Response.StatusCode = StatusCodes.Status200OK;
            return Content("<h2>Welcome to the Best Bank</h2>", "text/html");
        }

        [Route("/account-details")]
        public IActionResult AccountDetails()
        {
            HttpContext.Response.StatusCode = StatusCodes.Status200OK;
            return Json(account);
        }

        [Route("/account-statement")]
        public IActionResult accountStatement()
        {
            HttpContext.Response.StatusCode = StatusCodes.Status200OK;
            //return new VirtualFileResult("/statement.pdf", "application/pdf");
            return File("/statement.pdf", "application/pdf");
        }
    }
}