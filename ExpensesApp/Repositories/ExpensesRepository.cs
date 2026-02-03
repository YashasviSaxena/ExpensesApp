using ExpensesApp.DataAccess;
using ExpensesApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExpensesApp.Repositories
{
    public class ExpensesRepository : IExpensesRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpensesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ExpenseModel>> GetAllExpensesAsync()
        {
            return await _context.ExpensesTable
                .AsNoTracking()
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExpenseModel>> SearchAsync(string term)
        {
            return await _context.ExpensesTable
                .Where(e => e.Description.Contains(term) || e.Category.Contains(term))
                .ToListAsync();
        }

        public async Task<ExpenseModel?> GetExpenseByIdAsync(int id)
        {
            return await _context.ExpensesTable.FindAsync(id);
        }

        public async Task AddAsync(ExpenseModel expense)
        {
            _context.ExpensesTable.Add(expense);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ExpenseModel expense)
        {
            _context.ExpensesTable.Update(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var expense = await _context.ExpensesTable.FindAsync(id);
            if (expense != null)
            {
                _context.ExpensesTable.Remove(expense);
                await _context.SaveChangesAsync();
            }
        }
    }
}
