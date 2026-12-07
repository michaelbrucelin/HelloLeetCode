using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0930
{
    public class Solution0930 : Interface0930
    {
        /// <summary>
        /// 枚举右，维护左
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="goal"></param>
        /// <returns></returns>
        public int NumSubarraysWithSum(int[] nums, int goal)
        {
            int result = 0, sum = 0, len = nums.Length;
            Dictionary<int, int> map = new Dictionary<int, int>() { { 0, 1 } };
            for (int i = 0; i < len; i++)
            {
                sum += nums[i];
                if (map.TryGetValue(sum - goal, out int _cnt1)) result += _cnt1;
                if (map.TryGetValue(sum, out int _cnt2)) map[sum] = ++_cnt2; else map.Add(sum, 1);
            }

            return result;
        }
    }
}
