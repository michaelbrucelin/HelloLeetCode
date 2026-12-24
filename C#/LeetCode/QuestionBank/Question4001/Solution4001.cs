using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4001
{
    public class Solution4001 : Interface4001
    {
        /// <summary>
        /// 双指针
        /// </summary>
        /// <param name="series1"></param>
        /// <param name="series2"></param>
        /// <returns></returns>
        public IList<IList<int>> AggregateTimeSeries(int[][] series1, int[][] series2)
        {
            IList<IList<int>> result = [];
            int p1 = 0, p2 = 0, len1 = series1.Length, len2 = series2.Length;
            while (p1 < len1 && p2 < len2) switch (series1[p1][0] - series2[p2][0])
                {
                    case < 0: result.Add([series1[p1][0], series1[p1][1] + series2[p2][1]]); p1++; break;
                    case > 0: result.Add([series2[p2][0], series2[p2][1] + series1[p1][1]]); p2++; break;
                    default: result.Add([series1[p1][0], series1[p1][1] + series2[p2][1]]); p1++; p2++; break;
                }
            while (p1 < len1) { result.Add([series1[p1][0], series1[p1][1]]); p1++; }
            while (p2 < len2) { result.Add([series2[p2][0], series2[p2][1]]); p2++; }

            return result;
        }
    }
}
