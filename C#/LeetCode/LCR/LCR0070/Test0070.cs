using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0070
{
    public class Test0070
    {
        public void Test()
        {
            Interface0070 solution = new Solution0070();
            int[] nums;
            int result, answer;
            int id = 0;

            // 1. 
            nums = [1, 1, 2, 3, 3, 4, 4, 8, 8];
            answer = 2;
            result = solution.SingleNonDuplicate(nums);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            nums = [3, 3, 7, 7, 10, 11, 11];
            answer = 10;
            result = solution.SingleNonDuplicate(nums);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
