using System;
using System.ComponentModel.DataAnnotations;

namespace ExpensesApp.Models
{
    public class ExpenseModel
    {
        public int Id { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive.")]
        public double Amount { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
