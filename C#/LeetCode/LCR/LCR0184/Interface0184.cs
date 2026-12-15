using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0184
{
    /// <summary>
    /// Your Checkout object will be instantiated and called as such:
    /// Checkout obj = new Checkout();
    /// int param_1 = obj.Get_max();
    /// obj.Add(value);
    /// int param_3 = obj.Remove();
    /// </summary>
    public interface Interface0184
    {
        // public Checkout(){ }

        public int Get_max();

        public void Add(int value);

        public int Remove();
    }
}
