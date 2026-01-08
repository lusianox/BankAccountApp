using BankApp.Models;

BankAccount account = null;
bool exit = false;

while (!exit)
{
    Console.WriteLine("=== BANK ACCOUNT MENU ===");
    Console.WriteLine("1. Create account");
    Console.WriteLine("2. Deposit");
    Console.WriteLine("3. Withdraw");
    Console.WriteLine("4. Show balance");
    Console.WriteLine("5. Show transactions");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");

    string option = Console.ReadLine();

    switch (option)
    {
        case "1": // Create account
            try
            {
                Console.Write("Enter owner name: ");
                string owner = Console.ReadLine();

                Console.Write("Enter initial balance: ");
                string balanceInput = Console.ReadLine();

                if (!int.TryParse(balanceInput, out int initialBalance))
                {
                    Console.WriteLine("Invalid balance.");
                    break;
                }

                account = new BankAccount(owner, initialBalance);
                Console.WriteLine("Account created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            break;

        case "2": // Deposit
            if (account == null)
            {
                Console.WriteLine("No account created yet.");
                break;
            }

            Console.Write("Enter deposit amount: ");
            string depositInput = Console.ReadLine();

            if (!int.TryParse(depositInput, out int depositAmount))
            {
                Console.WriteLine("Invalid amount.");
                break;
            }

            try
            {
                account.Deposit(depositAmount);
                Console.WriteLine("Deposit successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            break;

        case "3": // Withdraw
            if (account == null)
            {
                Console.WriteLine("No account created yet.");
                break;
            }

            Console.Write("Enter withdraw amount: ");
            string withdrawInput = Console.ReadLine();

            if (!int.TryParse(withdrawInput, out int withdrawAmount))
            {
                Console.WriteLine("Invalid amount.");
                break;
            }

            try
            {
                account.Withdraw(withdrawAmount);
                Console.WriteLine("Withdraw successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            break;

        case "4": // Show balance
            if (account == null)
            {
                Console.WriteLine("No account created yet.");
                break;
            }

            Console.WriteLine($"Current balance: ${account.Balance}");
            break;

        case "5": // Show transactions
            if (account == null)
            {
                Console.WriteLine("No account created yet.");
                break;
            }

            account.ShowTransactions();
            break;

        case "6": // Exit
            exit = true;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}
