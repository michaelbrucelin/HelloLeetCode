using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0010
{
    public class Solution0010 : Interface0010
    {
        /// <summary>
        /// 维护左，枚举右
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int SubarraySum(int[] nums, int k)
        {
            int result = 0, sum = 0, len = nums.Length;
            Dictionary<int, int> map = new Dictionary<int, int>() { { 0, 1 } };
            foreach (int num in nums)
            {
                sum += num;
                if (map.TryGetValue(sum - k, out int cnt)) result += cnt;
                if (map.TryGetValue(sum, out int _cnt)) map[sum] = ++_cnt; else map.Add(sum, 1);
            }

            return result;
        }
    }
}
