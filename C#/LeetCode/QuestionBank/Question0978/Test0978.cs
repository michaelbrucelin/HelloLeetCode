using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0978
{
    public class Test0978
    {
        public void Test()
        {
            Interface0978 solution = new Solution0978();
            int[] arr;
            int result, answer;
            int id = 0;

            // 1. 
            arr = [9, 4, 2, 10, 7, 8, 8, 1, 9];
            answer = 5;
            result = solution.MaxTurbulenceSize(arr);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            arr = [4, 8, 12, 16];
            answer = 2;
            result = solution.MaxTurbulenceSize(arr);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            arr = [100];
            answer = 1;
            result = solution.MaxTurbulenceSize(arr);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 4. 
            arr = [0, 8, 45, 88, 48, 68, 28, 55, 17, 24];
            answer = 8;
            result = solution.MaxTurbulenceSize(arr);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
