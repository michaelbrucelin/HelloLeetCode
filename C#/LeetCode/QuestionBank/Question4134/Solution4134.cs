using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4134
{
    public class Solution4134 : Interface4134
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int[] SimulateArray(int[] nums, int k)
        {
            int len = nums.Length;
            if (len == 1 || k == 0) return nums;
            for (int i = 1; i < len; i++) if (nums[i] >= nums[i - 1]) goto GOTO;
            return nums;
        GOTO:;

            int[] result = new int[len], _result = new int[len];
            Array.Copy(nums, result, len);
            while (k-- > 0)
            {
                _result[0] = result[0] + (result[0] <= result[1] ? -1 : 0);
                _result[len - 1] = result[len - 1] + (result[len - 1] > result[len - 2] ? 1 : 0);
                for (int i = 1; i < len - 1; i++) _result[i] = result[i] + (result[i] <= result[i + 1] ? -1 : 0) + (result[i] > result[i - 1] ? 1 : 0);

                Array.Copy(_result, result, len);
            }

            return result;
        }
    }
}
