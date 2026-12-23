using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0119
{
    public class Solution0119 : Interface0119
    {
        /// <summary>
        /// 排序
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int LongestConsecutive(int[] nums)
        {
            if (nums.Length < 2) return nums.Length;

            int[] _nums = [.. new HashSet<int>(nums)];
            Array.Sort(_nums);
            int result = 1, _result = 1, ptr = 0, len = _nums.Length;
            while (++ptr < len)
            {
                if (_nums[ptr] != _nums[ptr - 1] + 1)
                {
                    result = Math.Max(result, _result);
                    _result = 1;
                }
                else
                {
                    _result++;
                }
            }
            result = Math.Max(result, _result);

            return result;
        }
    }
}
