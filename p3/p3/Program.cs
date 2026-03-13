
namespace p3
{
    class Program
    {
        static void Main(string[] args)
        {
            double distance = InputDouble("Distance in kilometers: ");
            double fuelConsumption = InputDouble("Average fuel consumption per 100km: ");
            double priceForLiter = InputDouble("Price for liter: ");
            double averageSpeed = InputDouble("Average speed: ");

            double totalFuel = CalculateFuelNeeded(distance, fuelConsumption);
            double tripCost = CalculateTripCost(totalFuel, priceForLiter);
		    double totalTime = CalculateTravelTime(distance, averageSpeed);
		    double miles = ConvertToMiles(distance);
		    int totalHours = GetHours(totalTime);
		    int totalMinutes = GetMinutes(totalTime);
		    int stops = CalculateStops(totalTime);
		
		
		    PrintTripSummary(distance, miles, totalHours, totalMinutes, totalFuel, tripCost, stops);
        }

        static double CalculateFuelNeeded(double distance, double fuelConsumption)
        {
            return distance * fuelConsumption / 100;
        }

        static double CalculateTripCost(double totalFuel, double priceForLiter)
        {
            return priceForLiter * totalFuel;
        }

        static double CalculateTravelTime(double distance, double averageSpeed)
        {
            return distance / averageSpeed;
        }

        static int GetHours(double travelTime)
        {
            return (int)travelTime;
        }

        static int GetMinutes(double travelTime)
        {
		    return (int)((travelTime % 1) * 60);
        }

        static int CalculateStops(double travelTime)
        {
            return (int)(travelTime / 2.5);
        }

		static double ConvertToMiles(double distance)
		{
            return distance * 0.621371;
		}

		static void PrintTripSummary(double distanceKm, double distanceMiles, int hours, int minutes, double totalFuel, double tripCost, int stops)
		{
		    Console.WriteLine("\n---Trip summary---");
			Console.WriteLine($"Distance: {distanceKm:F2} km ({distanceMiles:F2} miles)");
			Console.WriteLine($"Travel time: {hours} hours {minutes} minutes");
			Console.WriteLine($"Fuel needed: {totalFuel:F2} liters");
			Console.WriteLine($"Trip cost: {tripCost:F2}");
			Console.WriteLine($"The number of stops: {stops}");
		}

        static double InputDouble(string prompt)
        {
            double result;
            do
            {
                Console.Write(prompt);
            } while (!double.TryParse(Console.ReadLine(), out result));

            return result;
        }
    }
}
