using FinanceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Data.Service
{
    public class ExpenseService : IExpenseService
    {
        private readonly FinanceAppContext _context;

        public ExpenseService(FinanceAppContext context)
        {
            _context = context;
        }
        
        public async Task Add(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
        }

        // get all expenses from the database
        public async Task<IEnumerable<Expense>> GetAll()
        {
            var expenses = await _context.Expenses.ToListAsync();
            return expenses;
        }

        // Get chart data
        public IQueryable GetChartData()
        {
            var data = _context.Expenses
                               .GroupBy(e => e.Category)
                               .Select(g => new
                               {
                                   Category = g.Key,
                                   Total = g.Sum(e => e.Amount)
                               });
            return data;
        }
    }
}
