using System.Collections.Generic;
using System.Linq;

namespace SiemensProblema
{
    public static class StoreUtils
    {
        public static string GetTopCustomer(List<Order> orders)
        {
            return orders
                .GroupBy(order => order.ClientName)
                .Select(group => new
                {
                    Customer = group.Key,
                    TotalSpent = group.Sum(order => order.GetFinalTotal())
                })
                .OrderByDescending(x => x.TotalSpent)
                .First()
                .Customer;
        }
        //bonus
        public static Dictionary<string, int>GetPopularProducts(List<Order> orders)
        {
            return orders
                .SelectMany(order => order.Items)
                .GroupBy(item => item.ProductName)
                .ToDictionary(
                    Group => Group.Key,
                    Group => Group.Sum(item => item.Quantity)
                 );
        }
    }
}
