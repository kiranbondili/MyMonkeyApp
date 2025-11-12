using MyMonkeyApp;

class Program
{
	static void Main()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("============================");
			Console.WriteLine("   🐵 Monkey Console App   ");
			Console.WriteLine("============================");
			Console.WriteLine("1) List all monkeys");
			Console.WriteLine("2) Get details for a specific monkey by name");
			Console.WriteLine("3) Get a random monkey");
			Console.WriteLine("4) Exit");
			Console.Write("Select an option: ");

			var input = Console.ReadLine();
			Console.WriteLine();

			switch (input)
			{
				case "1":
					ListAllMonkeys();
					break;
				case "2":
					GetMonkeyByName();
					break;
				case "3":
					GetRandomMonkey();
					break;
				case "4":
					Console.WriteLine("Goodbye!");
					return;
				default:
					Console.WriteLine("Invalid option. Press any key to continue...");
					Console.ReadKey();
					break;
			}
		}
	}

	static void ListAllMonkeys()
	{
		var monkeys = MonkeyHelper.GetAllMonkeys();
		Console.WriteLine("Name                 | Location                | Population | Access Count");
		Console.WriteLine("---------------------|-------------------------|------------|-------------");
		foreach (var monkey in monkeys)
		{
			Console.WriteLine($"{monkey.Name,-20} | {monkey.Location,-23} | {monkey.Population,10} | {MonkeyHelper.GetAccessCount(monkey.Name),11}");
		}
		Console.WriteLine();
		Console.WriteLine("Press any key to return to menu...");
		Console.ReadKey();
	}

	static void GetMonkeyByName()
	{
		Console.Write("Enter monkey name: ");
		var name = Console.ReadLine();
		var monkey = MonkeyHelper.FindByName(name ?? string.Empty);
		if (monkey == null)
		{
			Console.WriteLine("Monkey not found.");
		}
		else
		{
			ShowMonkeyDetails(monkey);
		}
		Console.WriteLine();
		Console.WriteLine("Press any key to return to menu...");
		Console.ReadKey();
	}

	static void GetRandomMonkey()
	{
		var monkey = MonkeyHelper.GetRandomMonkey();
		ShowMonkeyDetails(monkey);
		Console.WriteLine();
		Console.WriteLine("Press any key to return to menu...");
		Console.ReadKey();
	}

	static void ShowMonkeyDetails(Monkey monkey)
	{
	Console.WriteLine("  .-\"\"\"\"-.   ");
	Console.WriteLine(" / -   -  \\");
	Console.WriteLine("|  o   o  |");
	Console.WriteLine("|    ^    |");
	Console.WriteLine("|  '-'    |");
	Console.WriteLine(" \\       /");
	Console.WriteLine("  '-----'  ");
		Console.WriteLine();
		Console.WriteLine($"Name: {monkey.Name}");
		Console.WriteLine($"Location: {monkey.Location}");
		Console.WriteLine($"Population: {monkey.Population}");
		Console.WriteLine($"Details: {monkey.Details}");
		Console.WriteLine($"Access Count: {MonkeyHelper.GetAccessCount(monkey.Name)}");
	}
}
