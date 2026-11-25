using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4097
{
    public class Solution4097 : Interface4097
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int MinMergedInteger(int[] nums)
        {
            int result = int.MaxValue, len = nums.Length;
            for (int i = 1, x, y, b; i < len; i += 2)
            {
                y = nums[i - 1]; x = nums[i];
                if (x == 0)
                {
                    y *= 10;
                }
                else
                {
                    b = 1;
                    while (x > 0) { b *= 10; x /= 10; }
                    y = y * b + nums[i];
                }
                result = Math.Min(result, y);
            }

            return result;
        }
    }
}
