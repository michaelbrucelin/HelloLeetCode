using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3885
{
    public class Solution3885
    {
    }

    /// <summary>
    /// 堆 + 字典
    /// </summary>
    public class EventManager : Interface3885
    {
        public EventManager(int[][] events)
        {
            Comparer<(int, int)> comparer = Comparer<(int, int)>.Create((x, y) => x.Item2 != y.Item2 ? y.Item2 - x.Item2 : x.Item1 - y.Item1);
            pripq = new PriorityQueue<(int, int), (int, int)>(comparer);
            map = new Dictionary<int, int>();
            foreach (int[] e in events) { pripq.Enqueue((e[0], e[1]), (e[0], e[1])); map.Add(e[0], e[1]); }
        }

        private PriorityQueue<(int, int), (int, int)> pripq;
        private Dictionary<int, int> map;

        public void UpdatePriority(int eventId, int newPriority)
        {
            if (map[eventId] != newPriority)
            {
                pripq.Enqueue((eventId, newPriority), (eventId, newPriority));
                map[eventId] = newPriority;
            }
        }

        public int PollHighest()
        {
            (int, int) item;
            while (pripq.Count > 0)
            {
                item = pripq.Dequeue();
                if (map.TryGetValue(item.Item1, out int pri) && item.Item2 == pri)
                {
                    map.Remove(item.Item1);
                    return item.Item1;
                }
            }
            return -1;
        }
    }
}
