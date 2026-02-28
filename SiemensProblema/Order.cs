using System;
using System.Collections.Generic;
using System.Text;

namespace SiemensProblema
{
    public class Order
    {
        public string ClientName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal GetTotalPrice()
        {
            return Items.Sum(item => item.GetSubtotal());
        }
        public decimal GetFinalTotal()
        {
            decimal total = GetTotalPrice();
            if(total>500)
            {
                return total * 0.9m;
            }
            return total;
        }
    }
}
