
using System;
using System.Collections.Generic;
using System.Linq;

// Order Class
public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // Sample Data
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Aruna", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Dharshini", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Elamathi", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Gopika", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "Harini", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Felcia", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        // 1. Display all delivered orders
        var deliveredOrders = orders.Where(o => o.IsDelivered);

        Console.WriteLine("DELIVERED ORDERS");

        Console.WriteLine(string.Join("\n",
            deliveredOrders.Select(o =>
                $"Order ID: {o.OrderId}, Customer: {o.CustomerName}, Amount: Rs.{o.TotalAmount}")));

        // 2. Display orders above Rs. 500
        var highValueOrders = orders.Where(o => o.TotalAmount > 500);

        Console.WriteLine("\nORDERS ABOVE Rs.500");

        Console.WriteLine(string.Join("\n",
            highValueOrders.Select(o =>
                $"{o.CustomerName} - Rs.{o.TotalAmount}")));

        // 3. Calculate total sales
        decimal totalSales = orders.Sum(o => o.TotalAmount);

        Console.WriteLine($"\nTOTAL SALES: Rs.{totalSales}");

        // 4. Calculate average order amount
        decimal averageOrder = orders.Average(o => o.TotalAmount);

        Console.WriteLine($"AVERAGE ORDER: Rs.{averageOrder}");

        // 5. Find the highest order
        var highestOrder = orders.OrderByDescending(o => o.TotalAmount).First();

        Console.WriteLine($"\nHIGHEST ORDER: {highestOrder.CustomerName} - Rs.{highestOrder.TotalAmount}");

        // 6. Find the lowest order
        var lowestOrder = orders.OrderBy(o => o.TotalAmount).First();

        Console.WriteLine($"LOWEST ORDER: {lowestOrder.CustomerName} - Rs.{lowestOrder.TotalAmount}");

        // 7. Group orders by category
        var categorySummary = orders
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalOrders = g.Count(),
                TotalAmount = g.Sum(o => o.TotalAmount)
            });

        Console.WriteLine("\nCATEGORY-WISE SALES");

        Console.WriteLine(string.Join("\n",
            categorySummary.Select(g =>
                $"{g.Category}: Orders = {g.TotalOrders}, Sales = Rs.{g.TotalAmount}")));

        // 8. Count delivered orders
        int deliveredCount = orders.Count(o => o.IsDelivered);

        Console.WriteLine($"\nDELIVERED ORDER COUNT: {deliveredCount}");

        // 9. Calculate delivered sales
        decimal deliveredSales = orders
            .Where(o => o.IsDelivered)
            .Sum(o => o.TotalAmount);

        Console.WriteLine($"DELIVERED SALES: Rs.{deliveredSales}");

        // 10. Display orders in descending order of amount
        var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);

        Console.WriteLine("\nORDERS SORTED BY AMOUNT");

        Console.WriteLine(string.Join("\n",
            sortedOrders.Select(o =>
                $"{o.CustomerName} - Rs.{o.TotalAmount}")));
    }
}
