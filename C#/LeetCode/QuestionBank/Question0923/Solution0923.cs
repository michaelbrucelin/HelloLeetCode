using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0923
{
    public class Solution0923 : Interface0923
    {
        /// <summary>
        /// 枚举右，维护左
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public int ThreeSumMulti(int[] arr, int target)
        {
            int result = 0, len = arr.Length;
            const int MOD = (int)1e9 + 7;
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 2, sum; i < len; i++)
            {
                for (int j = 0; j < i - 1; j++)
                {
                    sum = arr[j] + arr[i - 1];
                    if (map.TryGetValue(sum, out int _cnt1)) map[sum] = ++_cnt1; else map.Add(sum, 1);
                }
                if (map.TryGetValue(target - arr[i], out int _cnt2)) result = (result + _cnt2) % MOD;
            }

            return result;
        }
    }
}
