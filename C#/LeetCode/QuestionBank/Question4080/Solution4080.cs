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
    /// 模拟
    /// </summary>
    public class BusBooking : Interface4080
    {
        public BusBooking(int n)
        {
            mapab = new Dictionary<int, int[]>();
            mapcd = new Dictionary<int, int[]>();
            total = 0;
            min = 0;
        }

        private Dictionary<int, int[]> mapab, mapcd;
        private int total, min;

        public void Toggle(string seat)
        {
            int key = int.Parse(seat[1..]);
            switch (seat[0])
            {
                case 'A':
                    if (mapab.TryGetValue(key, out int[] va))
                    {
                        if (va[0] == 0) { total += (va[2] = 1 + va[1] * 2); min += 1; } else { total -= va[2]; min -= 1; }
                        va[0] = 1 - va[0];
                    }
                    else
                    {
                        mapab.Add(key, [1, 0, 1]); total += 1; min += 1;
                    }
                    break;
                case 'B':
                    if (mapab.TryGetValue(key, out int[] vb))
                    {
                        if (vb[1] == 0) { total += 1; min += 1; } else { total -= 1; min -= 1; }
                        vb[1] = 1 - vb[1];
                    }
                    else
                    {
                        mapab.Add(key, [0, 1, 0]); total += 1; min += 1;
                    }
                    break;
                case 'C':
                    if (mapcd.TryGetValue(key, out int[] vc))
                    {
                        if (vc[1] == 0) { total += 1; min += 1; } else { total -= 1; min -= 1; }
                        vc[1] = 1 - vc[1];
                    }
                    else
                    {
                        mapcd.Add(key, [0, 1, 0]); total += 1; min += 1;
                    }
                    break;
                case 'D':
                    if (mapcd.TryGetValue(key, out int[] vd))
                    {
                        if (vd[0] == 0) { total += (vd[2] = 1 + vd[1] * 2); min += 1; } else { total -= vd[2]; min -= 1; }
                        vd[0] = 1 - vd[0];
                    }
                    else
                    {
                        mapcd.Add(key, [1, 0, 1]); total += 1; min += 1;
                    }
                    break;
                default:
                    break;
            }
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
