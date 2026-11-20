using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0070
{
    public class Solution0070_2 : Interface0070
    {
        /// <summary>
        /// 位运算
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int SingleNonDuplicate(int[] nums)
        {
            int result = 0;
            foreach (int num in nums) result ^= num;
            return result;
        }
    }
}
