using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0504
{
    public class Test0504
    {
        public void Test()
        {
            Interface0504 solution = new Solution0504();
            int num;
            int[] result, answer;
            int id = 0;

            // 1. 
            num = 2;
            answer = [4, 1];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 2. 
            num = 1;
            answer = [2, -1];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 3. 
            num = 23;
            answer = [27, 15];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 4. 
            num = 67;
            answer = [69, 56];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 5. 
            num = 34;
            answer = [36, 33];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            //6. 
            num = 323;
            answer = [325, 312];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 7. 
            num = 124;
            answer = [143, 122];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 8. 
            num = 99999999;
            answer = [100000127, 99999728];
            result = solution.FindClosedNumbers(num);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");
        }
    }
}
