using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0911
{
    public class Solution0911_2
    {
    }

    /// <summary>
    /// 逻辑同TopVotedCandidate，不需要维护堆，只需要记录当前的winner即可
    /// </summary>
    public class TopVotedCandidate_2 : Interface0911
    {
        public TopVotedCandidate_2(int[] persons, int[] times)
        {
            map = new Dictionary<int, int>();
            list = new List<(int, int)>() { (-1, -1) };
            winner = score = -1;

            int len = persons.Length;
            for (int i = 0, person, time, count; i < len; i++)
            {
                person = persons[i]; time = times[i];
                if (map.TryGetValue(person, out count)) map[person] = ++count; else map.Add(person, count = 1);
                if (count >= score) { winner = person; score = count; }
                list.Add((time, winner));
            }
        }

        private Dictionary<int, int> map;  // <person, count>
        private List<(int, int)> list;     // <time,  person>
        private int winner, score;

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
