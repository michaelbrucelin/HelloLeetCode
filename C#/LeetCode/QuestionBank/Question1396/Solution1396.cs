using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1396
{
    public class Solution1396
    {
    }

    /// <summary>
    /// Hash 模拟
    /// </summary>
    public class UndergroundSystem
    {
        public UndergroundSystem()
        {
            checki = new Dictionary<int, (string, int)>();
            checko = new Dictionary<int, (string, int)>();
            times = new Dictionary<(string, string), (long, int)>();
        }

        Dictionary<int, (string, int)> checki, checko;
        Dictionary<(string, string), (long, int)> times;

        public void CheckIn(int id, string stationName, int t)
        {
            if (!checki.TryAdd(id, (stationName, t))) checki[id] = (stationName, t);
        }

        public void CheckOut(int id, string stationName, int t)
        {
            (string sin, int st) = checki[id];
            if (times.TryGetValue((sin, stationName), out var info))
                times[(sin, stationName)] = (info.Item1 + t - st, info.Item2 + 1);
            else
                times.Add((sin, stationName), (t - st, 1));
        }

        public double GetAverageTime(string startStation, string endStation)
        {
            (long sum, int cnt) = times[(startStation, endStation)];
            return 1D * sum / cnt;
        }
    }
}
