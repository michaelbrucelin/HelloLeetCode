using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4080
{
    /// <summary>
    /// Your BusBooking object will be instantiated and called as such:
    /// BusBooking obj = new BusBooking(n);
    /// obj.Toggle(seat);
    /// int param_2 = obj.GetTotalTime();
    /// int param_3 = obj.GetMinTime();
    /// </summary>
    public interface Interface4080
    {
        // public BusBooking(int n){ }

        public void Toggle(string seat);

        public int GetTotalTime();

        public int GetMinTime();
    }
}
