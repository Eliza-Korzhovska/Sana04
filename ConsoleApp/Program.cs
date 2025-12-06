using ConsoleApp;

internal class Program
{
    private static void Main(string[] args)
    {
        MyDate start = new MyDate(2025, 12, 6, 9, 0);
        MyDate finish = new MyDate(2025, 12, 6, 12, 30);
        Airplane plane = new Airplane("Kyiv", "London", start, finish);
        Console.WriteLine($"Airplane: {plane.GetStartCity()} -> {plane.GetFinishCity()}");
        Console.WriteLine($"Flight time: {plane.GetTotalTime()} min, Same day arrival: {plane.IsArrivingToday()}");
        Currency usd = new Currency("USD", 41.2);
        Product laptop = new Product("Laptop", 500, usd, 3, "Dell", 2.5);
        Console.WriteLine($"\nProduct: {laptop.GetName()}");
        Console.WriteLine($"Price per unit in UAH: {laptop.GetPriceInUAH()}");
        Console.WriteLine($"Total price in UAH: {laptop.GetTotalPriceInUAH()}");
        Console.WriteLine($"Total weight: {laptop.GetTotalWeight()} kg");
    }
}