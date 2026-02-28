using SiemensProblema;
using System;
using System.Collections.Generic;
namespace SiemensProblema
{
    class Program
    {
        //2.1.classes
        static void Main(String[] args)
        {
            var orders = new List<Order>();

            //first order
            var order1 = new Order();
            order1.ClientName = "Ana";
            order1.Items = new List<OrderItem>();

            order1.Items.Add(new OrderItem
            {
                ProductName = "Phone", Quantity = 2, Price= 3200
            });

            order1.Items.Add(new OrderItem
            {
                ProductName = "Laptop", Quantity = 1, Price = 2000
            });
            orders.Add(order1);

            //second order
            var order2 = new Order();
            order2.ClientName = "Maria";
            order2.Items.Add(new OrderItem
            {
                ProductName = "Headphones", Quantity = 2, Price = 300
            });

            order2.Items.Add(new OrderItem
            {
                ProductName="Mouse", Quantity=5, Price=45
            });

            order2.Items.Add(new OrderItem
            {
                ProductName = "Tablet", Quantity = 2, Price = 1500
            });
            orders.Add(order2);

            Console.WriteLine("App Store");

            //2.2.final price for the first order
            decimal totalFirstOrder = orders[0].GetFinalTotal();
            Console.WriteLine("Final price for the first order: " + totalFirstOrder);

            //2.3.the customer with the highest expenses
            string topCustomer = StoreUtils.GetTopCustomer(orders);
            Console.WriteLine("The customer with the highest expenses: " + topCustomer);

            //2.4.popular products
            Console.WriteLine("Popular products: ");
            Dictionary<string, int> popularProducts = StoreUtils.GetPopularProducts(orders);

            foreach(KeyValuePair<string,int> entry in popularProducts)
            {
                Console.WriteLine(entry.Key + ":" + entry.Value);
            }

            Console.ReadKey();
        }
    }
}