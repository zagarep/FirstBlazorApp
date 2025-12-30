using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
namespace LinqDemo
{
   public class Customer
    {
        public  int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName {  get; set; }
        public string Country {  get; set; }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice {  get; set; }
           
    }

    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ShippedDate {  get; set; }
    }

    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID {  get; set; }
        public int Quantity {  get; set; }
        public decimal Discount {  get; set; }
    }

    class Program
    {
        static void Main()
        {
            var Customer = new List<Customer>
            {
            new Customer { CustomerID = 1, FirstName = "John", LastName = "Doe", Country = "USA" },
            new Customer { CustomerID = 2, FirstName = "Jane", LastName = "Doe", Country = "USA" },
            new Customer { CustomerID = 3, FirstName = "Alice", LastName = "Smith", Country = "Canada" },
            new Customer { CustomerID = 4, FirstName = "Bob", LastName = "Smith", Country = "Canada" },
            new Customer { CustomerID = 5, FirstName = "Charlie", LastName = "Brown", Country = "USA" }
            };

            var Product = new List<Product>
            {
                 new Product { ProductID = 1, ProductName = "Chai", UnitPrice = 18.00M },
            new Product { ProductID = 2, ProductName = "Chang", UnitPrice = 19.00M },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", UnitPrice = 10.00M },
            new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", UnitPrice = 22.00M },
            new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", UnitPrice = 21.35M },
            new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", UnitPrice = 25.00M },
            new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", UnitPrice = 30.00M },
            new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", UnitPrice = 40.00M },
            new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", UnitPrice = 97.00M },
            new Product { ProductID = 10,ProductName = "Ikura", UnitPrice = 31.00M },
            new Product { ProductID = 11,ProductName = "Queso Cabrales", UnitPrice = 21.00M },
            new Product { ProductID = 12,ProductName = "Queso Manchego La Pastora", UnitPrice = 38.00M },
            new Product { ProductID = 13, ProductName = "Konbu", UnitPrice = 6.00M },
            new Product { ProductID = 14, ProductName = "Tofu", UnitPrice = 23.25M },
            new Product { ProductID = 15, ProductName = "Genen Shouyu", UnitPrice = 15.50M }
            };

            var Order = new List<Order>

            {
                new Order { OrderID = 1, CustomerID = 1, OrderDate = new DateTime(2022, 1, 1), ShippedDate = new DateTime(2022, 1, 10) },
                new Order { OrderID = 2, CustomerID = 1, OrderDate = new DateTime(2022, 2, 1), ShippedDate = new DateTime(2022, 2, 10) },
                new Order { OrderID = 3, CustomerID = 2, OrderDate = new DateTime(2022, 3, 1), ShippedDate = new DateTime(2022, 3, 10) },
                new Order { OrderID = 4, CustomerID = 3, OrderDate = new DateTime(2022, 4, 1), ShippedDate = new DateTime(2022, 4, 10) },
                new Order { OrderID = 5, CustomerID = 4, OrderDate = new DateTime(2022, 5, 1), ShippedDate = new DateTime(2022, 5, 10) },
                new Order { OrderID = 6, CustomerID = 5, OrderDate = new DateTime(2022, 6, 1), ShippedDate = new DateTime(2022, 6, 10) },
                new Order { OrderID = 7, CustomerID = 1, OrderDate = new DateTime(2022, 7, 1), ShippedDate = new DateTime(2022, 7, 10) },
                new Order { OrderID = 8, CustomerID = 2, OrderDate = new DateTime(2022, 8, 1), ShippedDate = new DateTime(2022, 8, 10) },
                new Order { OrderID = 9, CustomerID = 3, OrderDate = new DateTime(2022, 9, 1), ShippedDate = new DateTime(2022, 9, 10) },
                new Order { OrderID = 10,CustomerID = 4, OrderDate = new DateTime(2022,10,1), ShippedDate = new DateTime(2022, 10, 10) }
            };

            var OrderDetail = new List<OrderDetail>
            {
                new OrderDetail() { OrderDetailID = 1, OrderID = 1, ProductID = 1, Quantity = 5, Discount = 0.1m },
                new OrderDetail() { OrderDetailID = 2, OrderID = 1, ProductID = 2, Quantity = 3, Discount = 0m },
                new OrderDetail() { OrderDetailID = 3, OrderID = 2, ProductID = 3, Quantity = 2, Discount = 0.05m },
                new OrderDetail() { OrderDetailID = 4, OrderID = 2, ProductID = 4, Quantity = 1, Discount = 0m },
                new OrderDetail() { OrderDetailID = 5, OrderID = 3, ProductID = 5, Quantity = 4, Discount = 0m },
                new OrderDetail() { OrderDetailID = 6, OrderID = 4, ProductID = 6, Quantity = 2, Discount = 0m },
                new OrderDetail() { OrderDetailID = 7, OrderID = 4, ProductID = 7, Quantity = 1, Discount = 0m },
                new OrderDetail() { OrderDetailID = 8, OrderID = 5, ProductID = 8, Quantity = 3, Discount = 0m },
                new OrderDetail() { OrderDetailID = 9, OrderID = 5, ProductID = 9, Quantity = 2, Discount = 0m },
                new OrderDetail() { OrderDetailID = 10, OrderID = 5, ProductID = 10, Quantity = 1, Discount = 0m },
                new OrderDetail() { OrderDetailID = 11, OrderID = 6, ProductID = 1, Quantity = 4, Discount = 0m },
                new OrderDetail() { OrderDetailID = 12, OrderID = 7, ProductID = 2, Quantity = 1, Discount = 0m },
                new OrderDetail() { OrderDetailID = 13, OrderID = 7, ProductID = 3, Quantity = 2, Discount = 0m },
                new OrderDetail() { OrderDetailID = 14, OrderID = 7, ProductID = 4, Quantity = 3, Discount = 0.1m },
                new OrderDetail() { OrderDetailID = 15, OrderID = 8, ProductID = 5, Quantity = 7, Discount = 0m },
                new OrderDetail() { OrderDetailID = 16, OrderID = 8, ProductID = 6, Quantity = 1, Discount = 0m },
                new OrderDetail() { OrderDetailID = 17, OrderID = 9, ProductID = 7, Quantity = 2, Discount = 0m },
                new OrderDetail() { OrderDetailID = 18, OrderID = 10, ProductID = 8, Quantity = 3, Discount = 0m },
                new OrderDetail() { OrderDetailID = 19, OrderID = 10, ProductID = 9, Quantity = 1, Discount = 0m },
                new OrderDetail() { OrderDetailID = 20, OrderID = 10, ProductID = 10, Quantity = 4, Discount = 0m }
            };
            Console.WriteLine("Query 1: Customers in alphabetical order by last name");

            var query1 = Customer.OrderBy(c => c.LastName);
            foreach(var c in query1)
           
                Console.WriteLine($"{c.FirstName}  {c.LastName}");
                Console.WriteLine();
            

            Console.WriteLine("Query 2: Products in order of unit price, highest to lowest");

            var query2 = Product.OrderByDescending(p => p.UnitPrice);
            foreach (var p in query2)
                Console.WriteLine($"{p.ProductName}: Rs. {p.UnitPrice:F2}");
            Console.WriteLine();

            Console.WriteLine("Query 3: Orders shipped in October 2021");

            var query3 = Order.Where(o => o.ShippedDate.HasValue && o.ShippedDate.Value.Month == 10 && o.ShippedDate.Value.Year == 2022);
            foreach (var o in query3)
                Console.WriteLine($"Order {o.OrderID} shipped on {o.ShippedDate.Value.ToShortDateString()}");
            Console.WriteLine();

            Console.WriteLine("Query 4: Orders shipped to USA customers");
            var query4 = from o in Order
                         join c in Customer on o.CustomerID equals c.CustomerID
                         where c.Country == "USA"
                         select new { o.OrderID, c.Country };
            foreach (var item in query4)
                Console.WriteLine($"Order {item.OrderID}, shipped to {item.Country}");
            Console.WriteLine();

            // e. Products that were ordered at least once, with total quantity and revenue
            Console.WriteLine("Query 5: Products ordered, total quantity and revenue");
            var query5 = from od in OrderDetail
                         group od by od.ProductID into g
                         join p in Product  on g.Key equals p.ProductID
                         select new
                         {
                             Product = p.ProductName,
                             TotalQty = g.Sum(x => x.Quantity),
                             TotalRevenue = g.Sum(x => x.Quantity * p.UnitPrice * (1 - x.Discount))
                         };
            foreach (var item in query5)
            {
                Console.WriteLine($"Product: {item.Product}\nTotal Quantity Ordered: {item.TotalQty}\nTotal Revenue: Rs. {item.TotalRevenue:F2}\n");
            }

            // f. Top 5 customers by total amount spent
            Console.WriteLine("Query 6: Top 5 customers by total amount spent");
            var query6 = from o in Order
                         join od in OrderDetail on o.OrderID equals od.OrderID
                         join p in Product on od.ProductID equals p.ProductID
                         group new { o.CustomerID, Amount = od.Quantity * p.UnitPrice * (1 - od.Discount) } by o.CustomerID into g
                         join c in Customer on g.Key equals c.CustomerID
                         let total = g.Sum(x => x.Amount)
                         let count = Order.Count(x => x.CustomerID == c.CustomerID)
                         select new
                         {
                             Customer = $"{c.FirstName} {c.LastName}",
                             TotalSpent = total,
                             OrderCount = count,
                             AvgOrder = total / count
                         } into summary
                         orderby summary.TotalSpent descending
                         select summary;

            foreach (var item in query6.Take(5))
            {
                Console.WriteLine($"{item.Customer}: Total Amount Spent: Rs. {item.TotalSpent:F2}, Orders: {item.OrderCount}, Avg Order: Rs. {item.AvgOrder:F2}");
            }
            Console.WriteLine();

            // g. Most popular product by number of times ordered (sum of quantities)
            Console.WriteLine("Query 7: Most popular product by quantity ordered");
            var query7 = from od in OrderDetail
                         group od by od.ProductID into g
                         join p in Product on g.Key equals p.ProductID
                         orderby g.Sum(x => x.Quantity) descending
                         select new
                         {
                             Product = p.ProductName,
                             Quantity = g.Sum(x => x.Quantity)
                         };
            var popular = query7.First();
            Console.WriteLine($"The most popular product is {popular.Product}, ordered {popular.Quantity} times.");
        }
    }
}


        
