using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4139
{
    public class Solution4139 : Interface4139
    {
        /// <summary>
        /// 简单题，简单做
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int LongestGoodSubsequence(int[] nums)
        {
            return (nums.Length + 1) >> 1;
        }
    }
}
