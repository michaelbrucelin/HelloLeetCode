using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0851
{
    public class Solution0851 : Interface0851
    {
        /// <summary>
        /// 暴力枚举
        /// 
        /// TLE，参考测试用03
        /// </summary>
        /// <param name="richer"></param>
        /// <param name="quiet"></param>
        /// <returns></returns>
        public int[] LoudAndRich(int[][] richer, int[] quiet)
        {
            int n = quiet.Length;
            List<int>[] _richer = new List<int>[n];
            for (int i = 0; i < n; i++) _richer[i] = [];
            foreach (int[] i in richer) _richer[i[1]].Add(i[0]);

            int[] result = new int[n];
            for (int i = 0; i < n; i++)
            {
                result[i] = i;
                rec(_richer, quiet, i, ref result[i]);
            }

            return result;

            static void rec(List<int>[] richer, int[] quiet, int x, ref int y)
            {
                foreach (int _y in richer[x])
                {
                    if (quiet[_y] < quiet[y]) y = _y;
                    rec(richer, quiet, _y, ref y);
                }
            }
        }
    }
}
