using ExpensesApp.Models;
using ExpensesApp.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExpensesApp.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly IExpensesRepository _repo;

        public ExpensesController(IExpensesRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index(string searching)
        {
            IEnumerable<ExpenseModel> expenses;

            if (string.IsNullOrWhiteSpace(searching))
                expenses = await _repo.GetAllExpensesAsync();
            else
                expenses = await _repo.SearchAsync(searching);

            return View(expenses);
        }

        [HttpGet]
        public async Task<IActionResult> Save(int? id)
        {
            if (id == null)
                return PartialView("_AddEditForm", new ExpenseModel());

            var expense = await _repo.GetExpenseByIdAsync(id.Value);
            if (expense == null)
                return NotFound();

            return PartialView("_AddEditForm", expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ExpenseModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_AddEditForm", model);

            if (model.Id > 0)
                await _repo.UpdateAsync(model);
            else
                await _repo.AddAsync(model);

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}
