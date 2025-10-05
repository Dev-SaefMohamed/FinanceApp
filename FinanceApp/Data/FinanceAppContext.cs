
using FinanceApp.Models;
using Microsoft.EntityFrameworkCore; // ORM

namespace FinanceApp.Data
{
    public class FinanceAppContext : DbContext // the heart of Entity Framework [manage connection with DB, define the Tables with DbSet<>, implement CRUD]
    {

        // For the DbContext to work, it needs to know how to connect to the database (the type of database, the connection string, etc.).
        // This information is stored inside an object called DbContextOptions<FinanceAppContext>.

        // the constructor is the bridge that transfers the database connection settings from your app configuration into the EF Core DbContext.
        public FinanceAppContext(DbContextOptions<FinanceAppContext> options) : base(options) { }
    
        public DbSet<Expense> Expenses { get; set; }

    }
}
