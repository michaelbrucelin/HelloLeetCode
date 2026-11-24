using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0209
{
    public class Solution0209 : Interface0209
    {
        /// <summary>
        /// 滑动窗口
        /// </summary>
        /// <param name="target"></param>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int MinSubArrayLen(int target, int[] nums)
        {
            int result = int.MaxValue, sum = 0, p1 = 0, p2 = -1, len = nums.Length;
            while (p2 < len)
            {
                while (sum < target && p2 + 1 < len) sum += nums[++p2];
                if (sum < target) break;
                result = Math.Min(result, p2 - p1 + 1);
                while ((sum -= nums[p1++]) >= target) result = Math.Min(result, p2 - p1 + 1);
            }

            return result != int.MaxValue ? result : 0;
        }
    }
}
