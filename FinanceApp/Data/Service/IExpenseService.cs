using FinanceApp.Models;

namespace FinanceApp.Data.Service
{
    // signature of the service
    public interface IExpenseService
    {
        Task<IEnumerable<Expense>> GetAll();
        Task Add(Expense expense);

        // this interface for qury collection
        IQueryable GetChartData();
    }
}
