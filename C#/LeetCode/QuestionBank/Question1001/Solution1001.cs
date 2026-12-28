using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1001
{
    public class Solution1001 : Interface1001
    {
        /// <summary>
        /// Hash
        /// 记录下每一行，每一列，斜角线，逆斜角线方向被几盏灯照亮即可
        /// </summary>
        /// <param name="n"></param>
        /// <param name="lamps"></param>
        /// <param name="queries"></param>
        /// <returns></returns>
        public int[] GridIllumination(int n, int[][] lamps, int[][] queries)
        {
            HashSet<(int, int)> set = [];
            Dictionary<int, int>[] maps = [[], [], [], []];
            int r, c, cnt;
            foreach (int[] lamp in lamps) if (set.Add((r = lamp[0], c = lamp[1])))
                {
                    if (maps[0].TryGetValue(r, out cnt)) maps[0][r] = ++cnt; else maps[0].Add(r, 1);
                    if (maps[1].TryGetValue(c, out cnt)) maps[1][c] = ++cnt; else maps[1].Add(c, 1);
                    if (maps[2].TryGetValue(r - c, out cnt)) maps[2][r - c] = ++cnt; else maps[2].Add(r - c, 1);
                    if (maps[3].TryGetValue(r + c, out cnt)) maps[3][r + c] = ++cnt; else maps[3].Add(r + c, 1);
                }

            int len = queries.Length;
            int[] result = new int[len];
            for (int i = 0; i < len; i++)
            {
                (r, c) = (queries[i][0], queries[i][1]);
                if (maps[0].TryGetValue(r, out cnt) && cnt > 0 ||
                    maps[1].TryGetValue(c, out cnt) && cnt > 0 ||
                    maps[2].TryGetValue(r - c, out cnt) && cnt > 0 ||
                    maps[3].TryGetValue(r + c, out cnt) && cnt > 0) result[i] = 1;
                for (int _r = r - 1; _r <= r + 1; _r++) for (int _c = c - 1; _c <= c + 1; _c++) if (set.Remove((_r, _c)))
                        {
                            maps[0][_r]--; maps[1][_c]--; maps[2][_r - _c]--; maps[3][_r + _c]--;
                        }
            }

            return result;
        }
    }
}
