using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ExpenseTracker
{
    public class ExpenseService
    {
        private readonly string filePath = "expenses.json";
        private List<Expense> expenses = new List<Expense>();
        public ExpenseService()
        {
            LoadExpenses();
        }
        private void LoadExpenses()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                expenses = JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
            }
            else
            {
                expenses = new List<Expense>();
                SaveExpenses();
            }
        }
        private void SaveExpenses()
        {
            string json = JsonSerializer.Serialize(expenses, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        public void AddExpense(string description, decimal amount)
        {
            int newId = expenses.Count == 0 ? 1 : expenses.Max(max => max.Id) + 1;

            var newExpense = new Expense(
                id: newId,
                date: DateTime.Now,
                description: description,
                amount: amount
            );
            expenses.Add(newExpense);
            SaveExpenses();
            Console.WriteLine($"Added new expense: {description} - {amount}$ to the file");
        }
        public void ListExpenses()
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            Console.WriteLine("\nID | Date        | Description       | Amount");
            Console.WriteLine("-----------------------------------------------");

            foreach (var exp in expenses)
            {
                Console.WriteLine($"{exp.Id,-3} {exp.Date.ToString("yyyy-MM-dd"),-12} {exp.Description,-18} {exp.Amount}$");
            }

            Console.WriteLine();
        }
        public void DeleteExpense(int id)
        {
            var expense = expenses.FirstOrDefault(e => e.Id == id);

            if (expense == null)
            {
                Console.WriteLine($"Expense with ID {id} not found.");
                return;
            }

            expenses.Remove(expense);
            SaveExpenses();

            Console.WriteLine($"Expense with ID {id} has been deleted.");
        }
        public void UpdateExpense(int id, string? description, decimal? amount)
        {
            var expense = expenses.FirstOrDefault(e => e.Id == id);

            if (expense == null)
            {
                Console.WriteLine($"Expense with ID {id} not found.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(description))
                expense.Description = description;

            if (amount.HasValue && amount.Value > 0)
                expense.Amount = amount.Value;

            expense.Date = DateTime.Now;

            SaveExpenses();

            Console.WriteLine($"Expense with ID {id} has been updated.");
        }
        public void SummaryAll()
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses to summarize.");
                return;
            }

            decimal total = expenses.Sum(e => e.Amount);

            Console.WriteLine($"Total expenses: {total}$");
        }
        public void SummaryByMonth(int month)
        {
            var monthlyExpenses = expenses.Where(e => e.Date.Month == month).ToList();

            if (monthlyExpenses.Count == 0)
            {
                Console.WriteLine($"No expenses found for month {month}.");
                return;
            }

            decimal total = monthlyExpenses.Sum(e => e.Amount);

            Console.WriteLine($"Total expenses for month {month}: {total}$");
        }

    }
}
