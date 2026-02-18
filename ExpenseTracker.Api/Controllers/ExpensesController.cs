using System.Security.Claims;
using ExpenseTracker.Application.Expenses;
using ExpenseTracker.Application.Expenses.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
            {
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged(
            [FromQuery] GetExpensesRequest request)
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _expenseService.GetPagedAsync(userId, request);
            return Ok(result);
        }


        // [HttpPost]
        // public async Task<IActionResult> Create([FromBody] ExpenseCreateRequest request)
        // {
        //     var userId =
        //         User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        //         User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            
        //     if (string.IsNullOrWhiteSpace(userId))
        //     {
        //         return Unauthorized();
        //     }

        //     var id = await _expenseService.CreateAsync(userId, request);

        // }
    }
}
