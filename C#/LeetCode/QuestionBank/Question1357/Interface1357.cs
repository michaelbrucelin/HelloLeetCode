using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1357
{
    /// <summary>
    /// Your Cashier object will be instantiated and called as such:
    /// Cashier obj = new Cashier(n, discount, products, prices);
    /// double param_1 = obj.GetBill(product,amount);
    /// </summary>
    public interface Interface1357
    {
        // public Cashier(int n, int discount, int[] products, int[] prices) { }

        public double GetBill(int[] product, int[] amount);
    }
}
