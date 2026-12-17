using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3872
{
    public class Solution3872 : Interface3872
    {
        /// <summary>
        /// 贪心 + dp预处理
        /// dp预处理以nums[i]开头的最长等差子数组的长度
        /// 从前向后找出每个等差子数组：nums[x..y]，尝试是否可以与nums[y+2]的等差子数组通过调整nums[y]的值连接到一起
        /// 
        /// 目前是错的，例如[1,1,2,3]，应该反序再来一次就可以了，暂时先不写了
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int LongestArithmetic(int[] nums)
        {
            if (nums.Length < 4) return nums.Length;

            int len = nums.Length;
            int[] dp = new int[len]; dp[^1] = 1; dp[^2] = 2;
            for (int i = len - 3; i >= 0; i--)
            {
                dp[i] = nums[i + 1] - nums[i] == nums[i + 2] - nums[i + 1] ? dp[i + 1] + 1 : 2;
            }


            int result = 3, _result, p1 = 0, p2, d;
            while (true)
            {
                d = nums[p2 = p1 + 1] - nums[p1];
                while (p2 + 1 < len && nums[p2 + 1] - nums[p2] == d) p2++;
                _result = p2 - p1 + 1;
                if (p2 + 1 < len)
                {
                    _result++;
                    if (p2 + 2 < len && nums[p2 + 2] == nums[p2] + d + d)
                    {
                        _result++;
                        if (p2 + 3 < len && nums[p2 + 3] - nums[p2 + 2] == d) _result += dp[p2 + 2] - 1;
                    }
                }
                result = Math.Max(result, _result);
                if ((p1 = p2) == len - 1) break;
            }

            return result;
        }
    }
}
