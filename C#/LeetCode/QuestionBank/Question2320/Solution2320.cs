using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2320
{
    public class Solution2320 : Interface2320
    {
        /// <summary>
        /// DP
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        public int CountHousePlacements(int n)
        {
            int[,] dp = new int[n, 4];
            const int MOD = (int)1e9 + 7;
            dp[0, 0] = dp[0, 1] = dp[0, 2] = dp[0, 3] = 1;
            for (int i = 1; i < n; i++)
            {
                dp[i, 0] = (int)((0L + dp[i - 1, 0] + dp[i - 1, 1] + dp[i - 1, 2] + dp[i - 1, 3]) % MOD);
                dp[i, 1] = (dp[i - 1, 0] + dp[i - 1, 2]) % MOD;
                dp[i, 2] = (dp[i - 1, 0] + dp[i - 1, 1]) % MOD;
                dp[i, 3] = dp[i - 1, 0];
            }

            return (int)((0L + dp[n - 1, 0] + dp[n - 1, 1] + dp[n - 1, 2] + dp[n - 1, 3]) % MOD);
        }

        /// <summary>
        /// 逻辑完全同CountHousePlacements()，改为滚动数组
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        public int CountHousePlacements2(int n)
        {
            int[] dp = new int[4], _dp = new int[4];
            const int MOD = (int)1e9 + 7;
            dp[0] = dp[1] = dp[2] = dp[3] = 1;
            for (int i = 1; i < n; i++)
            {
                _dp[0] = (int)((0L + dp[0] + dp[1] + dp[2] + dp[3]) % MOD);
                _dp[1] = (dp[0] + dp[2]) % MOD;
                _dp[2] = (dp[0] + dp[1]) % MOD;
                _dp[3] = dp[0];
                Array.Copy(_dp, dp, 4);
            }

            return (int)((0L + dp[0] + dp[1] + dp[2] + dp[3]) % MOD);
        }
    }
}
