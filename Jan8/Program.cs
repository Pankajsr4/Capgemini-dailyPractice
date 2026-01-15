// // using System;

// // namespace Jan8App
// // {
// // 	public class InvalidPriceException : SystemException
// // 	{
// // 		public InvalidPriceException() : base("Price must be greater than zero.") { }
// // 		public InvalidPriceException(string message) : base(message) { }
// // 	}

// // 	public class InvalidQuantityException : SystemException
// // 	{
// // 		public InvalidQuantityException() : base("Quantity must be greater than zero.") { }
// // 		public InvalidQuantityException(string message) : base(message) { }
// // 	}

// // 	class Program
// // 	{
// // 		static void Main(string[] args)
// // 		{
// // 			try
// // 			{
// // 				string priceInput = Console.ReadLine();
// // 				decimal price = decimal.Parse(priceInput);
// // 				if (price <= 0)
// // 					throw new InvalidPriceException();

// // 				string qtyInput = Console.ReadLine();
// // 				int quantity = int.Parse(qtyInput);
// // 				if (quantity <= 0)
// // 					throw new InvalidQuantityException();

// // 				decimal total = price * quantity;
// // 				Console.WriteLine("Total cost is " + total.ToString("0.0"));
// // 			}
// // 			catch (InvalidPriceException ex)
// // 			{
// // 				Console.WriteLine("Error: " + ex.Message);
// // 			}
// // 			catch (InvalidQuantityException ex)
// // 			{
// // 				Console.WriteLine("Error: " + ex.Message);
// // 			}
// // 			catch (FormatException)
// // 			{
// // 				Console.WriteLine("Error: Please enter a valid number.");
// // 			}


// using System;

// public class Program
// {
// 	public static void Main(string[] args)
// 	{
// 		try
// 		{
// 			string ticketsInput = Console.ReadLine() ?? string.Empty;
// 			int numberOfTickets = int.Parse(ticketsInput);
// 			if (numberOfTickets <= 0)
// 				throw new ArgumentException("Number of tickets must be greater than 0.");

// 			string priceInput = Console.ReadLine() ?? string.Empty;
// 			decimal pricePerTicket = decimal.Parse(priceInput);
// 			if (pricePerTicket <= 0)
// 				throw new ArgumentException("Price per ticket must be greater than 0.");

// 			decimal totalCost = numberOfTickets * pricePerTicket;
// 			Console.WriteLine("Total ticket cost: " + totalCost.ToString());
// 		}
// 		catch (ArgumentException ex)
// 		{
// 			Console.WriteLine("Error: " + ex.Message);
// 		}
// 		catch (FormatException)
// 		{
// 			Console.WriteLine("Error: Please enter a valid number.");
// 		}
// 		catch (Exception)
// 		{
// 			Console.WriteLine("Error: An unexpected error occurred.");
// 		}
// 	}
// }





// using System;

// public class CricketMatch
// {
// 	public int[] playerScores = new int[5];
// 	public int currentIndex = 0;

// 	public void AddPlayerScore(int score)
// 	{
// 		if (score < 0 || score > 50)
// 			throw new ArgumentException("Invalid score. Score must be between 0 and 50.");

// 		if (currentIndex >= 5)
// 			throw new InvalidOperationException("Cannot add more than 5 player scores.");

// 		playerScores[currentIndex++] = score;
// 	}

// 	public int CalculateTotalScore()
// 	{
// 		int total = 0;
// 		for (int i = 0; i < currentIndex; i++)
// 			total += playerScores[i];
// 		return total;
// 	}
// }

// public class Program
// {
// 	public static void Main(string[] args)
// 	{
// 		try
// 		{
// 			string input = Console.ReadLine() ?? string.Empty;
// 			string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

// 			CricketMatch match = new CricketMatch();

// 			foreach (var p in parts)
// 			{
// 				int score = int.Parse(p);
// 				match.AddPlayerScore(score);
// 			}

// 			int total = match.CalculateTotalScore();
// 			Console.WriteLine("Total score of the cricket team: " + total);
// 		}
// 		catch (ArgumentException ex)
// 		{
// 			Console.WriteLine("Error: " + ex.Message);
// 		}
// 		catch (InvalidOperationException ex)
// 		{
// 			Console.WriteLine("Error: " + ex.Message);
// 		}
// 	}
// }





