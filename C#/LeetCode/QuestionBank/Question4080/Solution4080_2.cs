using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4080
{
    public class Solution4080_2
    {
    }

    /// <summary>
    /// 模拟
    /// 逻辑完全同Solution4080，只是将Hash改为数组
    /// </summary>
    public class BusBooking_2 : Interface4080
    {
        public BusBooking_2(int n)
        {
            mapab = new int[n + 1, 3];
            mapcd = new int[n + 1, 3];
            total = 0;
            min = 0;
        }

        private int[,] mapab, mapcd;
        private int total, min;

        public void Toggle(string seat)
        {
            int id = int.Parse(seat[1..]);
            switch (seat[0])
            {
                case 'A':
                    if (mapab[id, 0] == 0) { total += (mapab[id, 2] = 1 + mapab[id, 1] * 2); min += 1; } else { total -= mapab[id, 2]; min -= 1; }
                    mapab[id, 0] = 1 - mapab[id, 0];
                    break;
                case 'B':
                    if (mapab[id, 1] == 0) { total += 1; min += 1; } else { total -= 1; min -= 1; }
                    mapab[id, 1] = 1 - mapab[id, 1];
                    break;
                case 'C':
                    if (mapcd[id, 1] == 0) { total += 1; min += 1; } else { total -= 1; min -= 1; }
                    mapcd[id, 1] = 1 - mapcd[id, 1];
                    break;
                case 'D':
                    if (mapcd[id, 0] == 0) { total += (mapcd[id, 2] = 1 + mapcd[id, 1] * 2); min += 1; } else { total -= mapcd[id, 2]; min -= 1; }
                    mapcd[id, 0] = 1 - mapcd[id, 0];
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
