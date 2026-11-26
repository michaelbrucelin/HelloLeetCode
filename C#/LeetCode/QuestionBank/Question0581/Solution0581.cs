using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0581
{
    public class Solution0581 : Interface0581
    {
        /// <summary>
        /// 找出“最小前缀数组”与“最大后缀数组”即可
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int FindUnsortedSubarray(int[] nums)
        {
            if (nums.Length == 1) return 0;

            int left = 0, right = nums.Length - 1, len = nums.Length;
            int[] buffer = new int[len];
            buffer[0] = nums[0];
            for (int i = 1; i < len; i++) buffer[i] = Math.Max(buffer[i - 1], nums[i]);
            for (int i = len - 1; i > 0; i--) if (nums[i] >= buffer[i - 1]) right = i - 1; else break;
            if (right == 0) return 0;
            buffer[^1] = nums[^1];
            for (int i = len - 2; i >= 0; i--) buffer[i] = Math.Min(buffer[i + 1], nums[i]);
            for (int i = 0; i < len - 1; i++) if (nums[i] <= buffer[i + 1]) left = i + 1; else break;

            return right - left + 1;
        }
    }
}
