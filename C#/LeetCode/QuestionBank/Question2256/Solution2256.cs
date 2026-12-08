using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2256
{
    public class Solution2256 : Interface2256
    {
        /// <summary>
        /// 枚举
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int MinimumAverageDifference(int[] nums)
        {
            int result = -1, len = nums.Length;
            long max = long.MaxValue, diff, lsum = 0, rsum = 0;
            for (int i = 0; i < len; i++) rsum += nums[i];
            for (int i = 1; i < len; i++)
            {
                lsum += nums[i - 1]; rsum -= nums[i - 1];
                diff = Math.Abs(lsum / i - rsum / (len - i));
                if (diff < max) { result = i - 1; max = diff; }
            }
            if ((diff = (lsum + rsum) / len) < max) result = len - 1;

            return result;
        }
    }
}
