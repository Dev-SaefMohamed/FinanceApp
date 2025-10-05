using FinanceApp.Data;
using FinanceApp.Data.Service;
using FinanceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers
{
    public class ExpensesController : Controller
    {

        private readonly IExpenseService _expenseService;

        // constructor
        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        // Task : mean the fn will return a result in the future (async programming) like a promise in js
        public async Task<IActionResult> Index()
        {
            // get all expenses from the database
            var expenses = await _expenseService.GetAll();

            return View(expenses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                await _expenseService.Add(expense);

                return RedirectToAction("Index"); // VIEW
            }
            
            return View(expense);
        }
        public IActionResult GetChart()
        {
            var data = _expenseService.GetChartData();
            return Json (data);
        }
    }
}
