using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1003
{
    public class Test1003
    {
        public void Test()
        {
            Interface1003 solution = new Solution1003();
            int[] arr; int target;
            int result, answer;
            int id = 0;

            // 1. 
            arr = [15, 16, 19, 20, 25, 1, 3, 4, 5, 7, 10, 14]; target = 5;
            answer = 8;
            result = solution.Search(arr, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            arr = [15, 16, 19, 20, 25, 1, 3, 4, 5, 7, 10, 14]; target = 11;
            answer = -1;
            result = solution.Search(arr, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            arr = [1, 1, 1, 1, 1, 2, 1, 1, 1]; target = 2;
            answer = 5;
            result = solution.Search(arr, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 4. 
            arr = [2, 1, 2, 2, 2]; target = 2;
            answer = 0;
            result = solution.Search(arr, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
