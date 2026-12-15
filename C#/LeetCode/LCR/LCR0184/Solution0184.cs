using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0184
{
    public class Solution0184
    {
    }

    /// <summary>
    /// 堆 + 懒删除
    /// </summary>
    public class Checkout
    {
        public Checkout()
        {
            queue = new Queue<int>();
            maxpq = new PriorityQueue<int, int>();
            map = new Dictionary<int, int>();
        }

        private Queue<int> queue;
        private PriorityQueue<int, int> maxpq;
        private Dictionary<int, int> map;

        public int Get_max()
        {
            int x;
            while (maxpq.Count > 0 && map.ContainsKey(maxpq.Peek()))
            {
                x = maxpq.Dequeue();
                if (map[x] == 1) map.Remove(x); else map[x]--;
            }
            return maxpq.Count > 0 ? maxpq.Peek() : -1;
        }

        public void Add(int value)
        {
            queue.Enqueue(value);
            maxpq.Enqueue(value, -value);
        }

        public int Remove()
        {
            if (queue.Count == 0) return -1;
            int x = queue.Dequeue();
            if (map.TryGetValue(x, out int cnt)) map[x] = ++cnt; else map.Add(x, 1);
            return x;
        }
    }
}
