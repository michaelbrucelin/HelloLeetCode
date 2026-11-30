using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1357
{
    public class Solution1357
    {
    }

    /// <summary>
    /// 模拟
    /// </summary>
    public class Cashier
    {
        public Cashier(int n, int discount, int[] products, int[] prices)
        {
            this.n = n;
            this.id = 0;
            this.discount = 1 - discount / 100D;
            this.prices = prices;
            this.products = new Dictionary<int, int>();
            for (int i = 0, len = products.Length; i < len; i++) this.products.Add(products[i], i);
        }

        private int n, id;
        private double discount;
        private Dictionary<int, int> products;
        private int[] prices;

        public double GetBill(int[] product, int[] amount)
        {
            double price = 0;
            for (int i = 0, len = product.Length; i < len; i++) price += prices[products[product[i]]] * amount[i];
            if (++id == n)
            {
                id = 0;
                return price * discount;
            }

            return price;
        }
    }
}
