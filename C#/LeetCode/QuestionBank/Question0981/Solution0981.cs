using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0981
{
    public class Solution0981
    {
    }

    /// <summary>
    /// Hash + 二分
    /// </summary>
    public class TimeMap : Interface0981
    {
        public TimeMap()
        {
            map = new Dictionary<string, List<(int, string)>>();
        }

        private Dictionary<string, List<(int, string)>> map;

        public void Set(string key, string value, int timestamp)
        {
            if (map.TryGetValue(key, out var _map)) _map.Add((timestamp, value)); else map.Add(key, [(timestamp, value)]);
        }

        public string Get(string key, int timestamp)
        {
            if (map.TryGetValue(key, out var list))
            {
                string result = "";
                int lo = 0, hi = list.Count - 1, mid;
                while (lo <= hi)
                {
                    mid = lo + ((hi - lo) >> 1);
                    if (list[mid].Item1 <= timestamp) { result = list[mid].Item2; lo = mid + 1; } else hi = mid - 1;
                }
                return result;
            }

            return "";
        }
    }
}
