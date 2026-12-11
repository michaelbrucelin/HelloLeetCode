using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1614
{
    public class Solution1614 : Interface1614
    {
        /// <summary>
        /// 集合
        /// 使用 (斜率 + 直线与x周交点) 记录直线，更严谨的斜率记录方式是用两个互质的整数表示，这里直接使用double
        /// </summary>
        /// <param name="points"></param>
        /// <returns></returns>
        public int[] BestLine(int[][] points)
        {
            Dictionary<(double, double), HashSet<int>> map = [];
            Dictionary<int, HashSet<int>> xmap = [], ymap = [];   // 记录斜率无穷大与斜率为0的直线
            int len = points.Length;
            double k, x;
            for (int i = 0, x1, y1, x2, y2; i < len; i++)
            {
                x1 = points[i][0]; y1 = points[i][1];
                for (int j = i + 1; j < len; j++)
                {
                    x2 = points[j][0]; y2 = points[j][1];
                    switch ((x2 - x1, y2 - y1))
                    {
                        case (0, _): if (xmap.TryGetValue(x1, out var _setx)) { _setx.Add(i); _setx.Add(j); } else xmap.Add(x1, [i, j]); break;
                        case (_, 0): if (ymap.TryGetValue(y1, out var _sety)) { _sety.Add(i); _sety.Add(j); } else ymap.Add(y1, [i, j]); break;
                        default:
                            k = 1D * (y2 - y1) / (x2 - x1); x = x1 - y1 * k;
                            if (map.TryGetValue((k, x), out var _set)) { _set.Add(i); _set.Add(j); } else map.Add((k, x), [i, j]);
                            break;
                    }
                }
            }

            int[] result = [-1, -1]; int cnt = 0;
            foreach (HashSet<int> set in xmap.Values) process(result, ref cnt, set);
            foreach (HashSet<int> set in ymap.Values) process(result, ref cnt, set);
            foreach (HashSet<int> set in map.Values) process(result, ref cnt, set);

            return result;

            static void process(int[] result, ref int cnt, HashSet<int> set)
            {
                if (set.Count < cnt) return;
                int min1 = int.MaxValue, min2 = int.MaxValue;
                foreach (int x in set) if (x < min1) { min2 = min1; min1 = x; } else if (x < min2) min2 = x;
                if (set.Count > cnt) { result[0] = min1; result[1] = min2; cnt = set.Count; }
                else if (set.Count == cnt && ((min1 < result[0]) || (min1 == result[0] && min2 < result[1]))) { result[0] = min1; result[1] = min2; }
            }
        }
    }
}
