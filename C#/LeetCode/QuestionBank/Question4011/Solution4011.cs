using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4011
{
    public class Solution4011 : Interface4011
    {
        /// <summary>
        /// 暴力枚举
        /// 使用前缀和加速计算奇数与偶数的数量
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public int CountRatioSubarrays(int[] nums, int a, int b)
        {
            int result = 0, len = nums.Length;
            int[] odds = new int[len + 1];
            for (int i = 0; i < len; i++) odds[i + 1] = odds[i] + (nums[i] & 1);
            for (int i = 0, x, y; i < len; i++) for (int j = i; j < len; j++) if ((y = odds[j + 1] - odds[i]) > 0)
                    {
                        x = j - i + 1 - y;
                        if (x * b <= y * a) result++;
                    }

            return result;
        }
    }
}
