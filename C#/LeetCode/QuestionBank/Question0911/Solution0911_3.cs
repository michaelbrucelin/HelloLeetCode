using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0911
{
    public class Solution0911_3
    {
    }

    /// <summary>
    /// 逻辑同TopVotedCandidate_2，不需要提前初始化全部的投票，按需处理
    /// </summary>
    public class TopVotedCandidate_3 : Interface0911
    {
        public TopVotedCandidate_3(int[] persons, int[] times)
        {
            this.persons = persons;
            this.times = times;
            map = new Dictionary<int, int>();
            list = new List<(int, int)>() { (-1, -1) };
            winner = score = -1; idx = 0;
        }

        private int[] persons, times;
        private Dictionary<int, int> map;  // <person, count>
        private List<(int, int)> list;     // <time,  person>
        private int winner, score, idx;

        public int Q(int t)
        {
            Count(t);
            int person = -1, lo = 0, hi = list.Count - 1, mid;
            while (lo <= hi)
            {
                mid = lo + ((hi - lo) >> 1);
                if (list[mid].Item1 <= t) { person = list[mid].Item2; lo = mid + 1; } else hi = mid - 1;
            }

            return person;
        }

        private void Count(int t)
        {
            int person, time, count, len = persons.Length;
            while (idx < len && times[idx] <= t)
            {
                person = persons[idx]; time = times[idx];
                if (map.TryGetValue(person, out count)) map[person] = ++count; else map.Add(person, count = 1);
                if (count >= score) { winner = person; score = count; }
                list.Add((time, winner));
                idx++;
            }
        }
    }
}
