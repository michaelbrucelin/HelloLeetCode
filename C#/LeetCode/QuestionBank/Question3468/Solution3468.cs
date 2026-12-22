using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3468
{
    public class Solution3468 : Interface3468
    {
        /// <summary>
        /// 计算最小的“偏移量”区间
        /// </summary>
        /// <param name="original"></param>
        /// <param name="bounds"></param>
        /// <returns></returns>
        public int CountArrays(int[] original, int[][] bounds)
        {
            int lo = int.MaxValue, hi = int.MaxValue, len = original.Length;
            for (int i = 0; i < len; i++)
            {
                lo = Math.Min(lo, original[i] - bounds[i][0]);
                hi = Math.Min(hi, bounds[i][1] - original[i]);
                if (lo + hi < -1) return 0;
            }

            return lo + hi + 1;
        }
    }
}
