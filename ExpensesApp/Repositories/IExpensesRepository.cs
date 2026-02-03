using ExpensesApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExpensesApp.Repositories
{
    public interface IExpensesRepository
    {
        Task<IEnumerable<ExpenseModel>> GetAllExpensesAsync();
        Task<IEnumerable<ExpenseModel>> SearchAsync(string term);
        Task<ExpenseModel?> GetExpenseByIdAsync(int id);
        Task AddAsync(ExpenseModel expense);
        Task UpdateAsync(ExpenseModel expense);
        Task DeleteAsync(int id);
    }
}
