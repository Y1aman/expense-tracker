using ExpenseTracker;

var service = new ExpenseService();
var text = "choose a service or type 'exit' to quit";
Console.WriteLine("\nchoose a service");
Console.WriteLine("-------------------------");
Console.WriteLine("- add: to add a new expense");
Console.WriteLine("- list: to list your expenses");
Console.WriteLine("- delete: to delete a specific expense");
Console.WriteLine("- update: to update a specific expense");
Console.WriteLine("- summary: to summary your expenses");
Console.WriteLine("- exit: to quit the program");
Console.WriteLine("");
Console.WriteLine("");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    var parts = input.Split(" ");
    var command = parts[0].ToLower();

    if (command == "exit")
        break;

    switch (command)
    {
        case "add":
            HandleAdd(parts, service);
            Console.WriteLine(text);
            break;

        case "list":
            service.ListExpenses();
            Console.WriteLine(text);
            break;

        case "delete":
            HandleDelete(parts, service);
            Console.WriteLine(text);

            break;

        case "update":
            HandleUpdate(parts, service);
            Console.WriteLine(text);

            break;

        case "summary":
            HandleSummary(parts, service);
            Console.WriteLine(text);

            break;

        default:
            Console.WriteLine("Unknown command.");
            Console.WriteLine(text);

            break;
    }
}

static void HandleAdd(string[] parts, ExpenseService service)
{
    Console.Write("Enter description: ");
    string description = Console.ReadLine();

    Console.Write("Enter amount: ");
    string amountText = Console.ReadLine();

    if (!decimal.TryParse(amountText, out decimal amount) || amount <= 0)
    {
        Console.WriteLine("Invalid amount.");
        return;
    }

    service.AddExpense(description, amount);
    Console.WriteLine("Expense added successfully!");
}

static void HandleDelete(string[] parts, ExpenseService service)
{
    Console.Write("Enter the ID to delete: ");
    var inputId = Console.ReadLine();

    if (!int.TryParse(inputId, out int id) || id <= 0)
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    service.DeleteExpense(id);
    Console.WriteLine("Expense deleted successfully!");
}


static void HandleUpdate(string[] parts, ExpenseService service)
{
    Console.Write("Enter the ID to update: ");
    var inputId = Console.ReadLine();

    if (!int.TryParse(inputId, out int id) || id <= 0)
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Console.Write("Enter new description (leave empty to skip): ");
    string description = Console.ReadLine();

    Console.Write("Enter new amount (leave empty to skip): ");
    string amountInput = Console.ReadLine();

    decimal? amount = null;

    if (!string.IsNullOrWhiteSpace(amountInput))
    {
        if (decimal.TryParse(amountInput, out decimal parsedAmount) && parsedAmount > 0)
        {
            amount = parsedAmount;
        }
        else
        {
            Console.WriteLine("Invalid amount.");
            return;
        }
    }

    if (string.IsNullOrWhiteSpace(description) && amount == null)
    {
        Console.WriteLine("No changes provided.");
        return;
    }

    service.UpdateExpense(id, description, amount ?? 0);
    Console.WriteLine("Expense updated successfully!");
}


static void HandleSummary(string[] parts, ExpenseService service)
{
    Console.Write("Enter month (1-12) or press Enter for all: ");
    var monthInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(monthInput))
    {
        service.SummaryAll();
        return;
    }

    if (!int.TryParse(monthInput, out int month) || month < 1 || month > 12)
    {
        Console.WriteLine("Invalid month.");
        return;
    }

    service.SummaryByMonth(month);
}

