using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4139
{
    public class Solution4139_err : Interface4139
    {
        private static readonly int[] primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];

        /// <summary>
        /// 简单题，简单做
        /// 
        /// 竟然做错了，这里保证了每个质数都不相同，题目没要求不相同
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int LongestGoodSubsequence(int[] nums)
        {
            if (nums.Length == 0) return 0;

            int result = 0, id = 0, len = nums.Length;
            while ((id += primes[result++]) < len) ;

            return result;
        }
    }
}
