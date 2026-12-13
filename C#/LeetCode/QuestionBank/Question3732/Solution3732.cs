using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3732
{
    public class Solution3732 : Interface3732
    {
        /// <summary>
        /// 分类讨论
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public long MaxProduct(int[] nums)
        {
            long max1 = int.MinValue, max2 = int.MinValue, min1 = int.MaxValue, min2 = int.MaxValue;
            for (int i = 0, num, len = nums.Length; i < len; i++)
            {
                num = nums[i];
                if (num > max1) { max2 = max1; max1 = num; } else if (num > max2) max2 = num;
                if (num < min1) { min2 = min1; min1 = num; } else if (num < min2) min2 = num;
            }

            long result = Math.Max(Math.Abs(max1 * min1), Math.Max(Math.Abs(max1 * max2), Math.Abs(min1 * min2)));
            return result * 100000;
        }

        public long MaxProduct2(int[] nums)
        {
            long max1 = int.MinValue, max2 = int.MinValue;
            for (int i = 0, num, len = nums.Length; i < len; i++)
            {
                num = Math.Abs(nums[i]);
                if (num > max1) { max2 = max1; max1 = num; } else if (num > max2) max2 = num;
            }

            return max1 * max2 * 100000;
        }
    }
}
