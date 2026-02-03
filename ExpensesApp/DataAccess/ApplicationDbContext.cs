using ExpensesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpensesApp.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This name must match what repository uses: ExpensesTable
        public DbSet<ExpenseModel> ExpensesTable { get; set; }
    }
}
