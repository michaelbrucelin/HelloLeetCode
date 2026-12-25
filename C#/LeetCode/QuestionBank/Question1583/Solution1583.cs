using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1583
{
    public class Solution1583 : Interface1583
    {
        /// <summary>
        /// Hash
        /// </summary>
        /// <param name="n"></param>
        /// <param name="preferences"></param>
        /// <param name="pairs"></param>
        /// <returns></returns>
        public int UnhappyFriends(int n, int[][] preferences, int[][] pairs)
        {
            int[,] points = new int[n, n];
            for (int i = 0; i < n; i++) for (int j = 0; j < n - 1; j++) points[i, preferences[i][j]] = j;

            HashSet<int> set = [];
            int x, y, u, v, len = pairs.Length;
            for (int i = 0; i < len; i++) for (int j = i + 1; j < len; j++)
                {
                    (x, y, u, v) = (pairs[i][0], pairs[i][1], pairs[j][0], pairs[j][1]);
                    if (points[x, y] > points[x, u] && points[u, v] > points[u, x]) { set.Add(x); set.Add(u); }
                    if (points[x, y] > points[x, v] && points[v, u] > points[v, x]) { set.Add(x); set.Add(v); }
                    if (points[y, x] > points[y, u] && points[u, v] > points[u, y]) { set.Add(y); set.Add(u); }
                    if (points[y, x] > points[y, v] && points[v, u] > points[v, y]) { set.Add(y); set.Add(v); }
                }

            return set.Count;
        }
    }
}
