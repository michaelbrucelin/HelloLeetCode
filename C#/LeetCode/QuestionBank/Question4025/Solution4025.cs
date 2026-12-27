using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4025
{
    public class Solution4025 : Interface4025
    {
        /// <summary>
        /// 阅读理解题
        /// </summary>
        /// <param name="period"></param>
        /// <param name="lights"></param>
        /// <param name="arrivalTime"></param>
        /// <returns></returns>
        public int MinPenalty(int period, int[] lights, int[] arrivalTime)
        {
            int result = 0, max = 0, y;
            foreach (int light in lights) max = Math.Max(max, light);
            foreach (int x in arrivalTime) if ((y = x % period) >= max) result = Math.Max(result, period - y);

            return result;
        }
    }
}
