using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0160
{
    public class Solution0160_2
    {
    }

    /// <summary>
    /// 用两个堆模拟
    /// </summary>
    public class MedianFinder_2
    {
        public MedianFinder_2()
        {
            minpq = new PriorityQueue<int, int>();
            maxpq = new PriorityQueue<int, int>();
        }

        private PriorityQueue<int, int> minpq, maxpq;

        public void AddNum(int num)
        {
            if (maxpq.Count == 0 || num <= maxpq.Peek())
            {
                minpq.Enqueue(num, -num);
                if (minpq.Count - maxpq.Count == 2)
                {
                    num = minpq.Dequeue();
                    maxpq.Enqueue(num, num);
                }
            }
            else
            {
                maxpq.Enqueue(num, num);
                if (maxpq.Count - minpq.Count == 1)
                {
                    num = maxpq.Dequeue();
                    minpq.Enqueue(num, -num);
                }
            }
        }

        public double FindMedian()
        {
            return minpq.Count > maxpq.Count ? minpq.Peek() : (0D + minpq.Peek() + maxpq.Peek()) / 2;
        }
    }
}
