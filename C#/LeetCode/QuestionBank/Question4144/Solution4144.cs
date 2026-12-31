using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4144
{
    public class Solution4144 : Interface4144
    {
        /// <summary>
        /// 枚举
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public double ExtremumRatioSum(int[] nums)
        {
            double result = 0, min, max; int len = nums.Length;
            for (int i = 0; i < len; i++)
            {
                min = max = nums[i];
                for (int j = i; j < len; j++)
                {
                    min = Math.Min(min, nums[j]);
                    max = Math.Max(max, nums[j]);
                    result += max / min;
                }
            }

            return result;
        }
    }
}
