using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4080
{
    public class Solution4080
    {
    }

    /// <summary>
    /// 没写完，先不写了，没读懂题
    /// </summary>
    public class BusBooking
    {
        public BusBooking(int n)
        {
            arr = new int[n, 2, 2];
            total = 0;
            min = 0;
            ids = [(0, 1), (0, 0), (1, 0), (1, 1)];
        }

        private int[,,] arr;
        private int total, min;
        private (int, int)[] ids;

        public void Toggle(string seat)
        {
            (int id1, int id2) = ids[seat[0] - 'A'];
            int _n = int.Parse(seat[1..]);
        }

        public int GetTotalTime()
        {
            return total;
        }

        public int GetMinTime()
        {
            return min;
        }
    }
}
