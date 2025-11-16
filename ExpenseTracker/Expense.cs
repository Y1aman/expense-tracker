using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker
{
    public class Expense
    {
        public int Id { get; set; }
        public string Description {  get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }

        public Expense(int id, string description, DateTime date, decimal amount)
        {
            Id = id;
            Description = description;
            Date = date;
            Amount = amount;
        }
    }
}
