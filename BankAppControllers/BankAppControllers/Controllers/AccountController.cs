using BankAppControllers.Model;
using Microsoft.AspNetCore.Mvc;

namespace BankAppControllers.Controllers
{
    public class AccountController : Controller
    {
        BankAccount account = new BankAccount()
        {
            accountNumber = 1001,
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

        [Route("/get-current-balance/{accountNumber:int?}")]
        public IActionResult getCurrentBalance()
        {
            //HttpContext.Response.StatusCode = StatusCodes.Status200OK;
            int accountNumber = 0;
            if (HttpContext.Request.RouteValues.ContainsKey("accountNumber"))
            {
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                accountNumber = Convert.ToInt32(HttpContext.Request.RouteValues["accountNumber"]);
            }
            else
            { 
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                return Content("Account number is required");
            }

            if (accountNumber == 1001)
            {
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                return Content($"Current balance for account number {accountNumber} is {account.balance}");
            }
            else
            {
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                return Content($"Account number have to be 1001");
            }
        }
    }
}