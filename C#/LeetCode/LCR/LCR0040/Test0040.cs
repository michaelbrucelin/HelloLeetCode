using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0040
{
    public class Test0040
    {
        public void Test()
        {
            Interface0040 solution = new Solution0040_2();
            string[] matrix;
            int result, answer;
            int id = 0;

            // 1. 
            matrix = ["10100", "10111", "11111", "10010"];
            answer = 6;
            result = solution.MaximalRectangle(matrix);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            matrix = [];
            answer = 0;
            result = solution.MaximalRectangle(matrix);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            matrix = ["0"];
            answer = 0;
            result = solution.MaximalRectangle(matrix);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 4. 
            matrix = ["1"];
            answer = 1;
            result = solution.MaximalRectangle(matrix);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 5. 
            matrix = ["00"];
            answer = 0;
            result = solution.MaximalRectangle(matrix);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
