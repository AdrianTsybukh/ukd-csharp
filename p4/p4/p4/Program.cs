namespace p4
{
	class Program
	{
		static void Main(string[] args)
		{
			Dictionary<string, double> catalog = new Dictionary<string, double> {
				{ "Coke", 30.0 },
				{ "Chicken", 60.0 },
				{ "Milk", 25.0 }
			};
			List<string> cart = new List<string>();
			
			int option;

			do
			{
				option = GetOption();
				switch (option) {
					case 1:
						ShowCatalog(catalog);
						break;
					case 2:
						AddToCart(Console.ReadLine(), catalog, cart);
						break;
					case 3:
						RemoveFromCart(Console.ReadLine(), cart);
						break;
					case 4:
						double total = CalculateTotal(catalog, cart);
						foreach (string product in cart)
						{
							Console.WriteLine($"{product}");
						}
						Console.WriteLine($"Total price: {total}");
						return;
				}
			} while(option != 0);
		}

		static void ShowCatalog(Dictionary<string, double> catalog)
		{
			foreach (var product in catalog)
			{
				Console.WriteLine($"{product.Key}: {product.Value}");
			}
		}

		static void AddToCart(string product, Dictionary<string, double> catalog, List<string> cart)
		{
			if (!catalog.ContainsKey(product))
			{
				Console.WriteLine("Product not found.");
				return;
			}
			cart.Add(product);
		}

		static void RemoveFromCart(string product, List<string> cart)
		{
			if (!cart.Contains(product))
			{
				Console.WriteLine("Product not found.");
				return;
			}
			cart.RemoveAll(item => item == product);
		}

		static double CalculateTotal(Dictionary<string, double> catalog, List<string> cart)
		{
			double total = 0;
			foreach (var product in cart)
			{
				total += catalog.GetValueOrDefault(product);
			}

			return total;
		}
		
		static int GetOption() {
			int result;
			do
			{
				Console.WriteLine("""
				                   [1] Show catalog;
				                   [2] Add to cart;
				                   [3] Remove from cart;
				                   [4] Order;
				                   [0] Exit;
				                   >>> 
				                  """);
			} while (!int.TryParse(Console.ReadLine(), out result));

			return result;
		}
	}
}