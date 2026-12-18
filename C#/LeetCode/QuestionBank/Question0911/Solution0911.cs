using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0911
{
    public class Solution0911
    {
    }

    /// <summary>
    /// 堆进行计票，二分进行查询
    /// </summary>
    public class TopVotedCandidate
    {
        public TopVotedCandidate(int[] persons, int[] times)
        {
            Comparer<(int, int)> comparer = Comparer<(int, int)>.Create((x, y) => x.Item1 != y.Item1 ? y.Item1 - x.Item1 : y.Item2 - x.Item2);
            maxpq = new PriorityQueue<int, (int, int)>(comparer);
            map = new Dictionary<int, int>();
            list = new List<(int, int)>() { (-1, -1) };

            int len = persons.Length;
            for (int i = 0, person, time, count; i < len; i++)
            {
                person = persons[i]; time = times[i];
                if (map.TryGetValue(person, out count)) map[person] = ++count; else map.Add(person, count = 1);
                maxpq.Enqueue(person, (count, time));
                person = maxpq.Peek();
                list.Add((time, person));
            }
        }

        private PriorityQueue<int, (int, int)> maxpq;  // <person, (count, last_time)>
        private Dictionary<int, int> map;              // <person, count>
        private List<(int, int)> list;                 // <time,  person>

        public int Q(int t)
        {
            int person = -1, lo = 0, hi = list.Count - 1, mid;
            while (lo <= hi)
            {
                mid = lo + ((hi - lo) >> 1);
                if (list[mid].Item1 <= t) { person = list[mid].Item2; lo = mid + 1; } else hi = mid - 1;
            }

            return person;
        }
    }
}
