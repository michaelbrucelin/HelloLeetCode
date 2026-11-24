using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0152
{
    public class Test0152
    {
        public void Test()
        {
            Interface0152 solution = new Solution0152();
            int[] nums;
            int result, answer;
            int id = 0;

            // 1. 
            nums = [2, 3, -2, 4];
            answer = 6;
            result = solution.MaxProduct(nums);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            nums = [-2, 0, -1];
            answer = 0;
            result = solution.MaxProduct(nums);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            nums = [2, -5, -2, -4, 3];
            answer = 24;
            result = solution.MaxProduct(nums);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
