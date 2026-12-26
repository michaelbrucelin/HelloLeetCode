using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1286
{
    public class Test1286
    {
        public void Test()
        {
            Interface1286 solution;
            string result1, answer1;
            bool result2, answer2;
            int id = 0;

            // 1. 
            solution = new CombinationIterator("abc", 2);
            result1 = solution.Next(); answer1 = "ab";
            Console.WriteLine($"{(result1 == answer1) + ",",-6} result: {result1}, answer: {answer1}");
            result2 = solution.HasNext(); answer2 = true;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result1 = solution.Next(); answer1 = "ac";
            Console.WriteLine($"{(result1 == answer1) + ",",-6} result: {result1}, answer: {answer1}");
            result2 = solution.HasNext(); answer2 = true;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result1 = solution.Next(); answer1 = "bc";
            Console.WriteLine($"{(result1 == answer1) + ",",-6} result: {result1}, answer: {answer1}");
            result2 = solution.HasNext(); answer2 = false;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");

            // 2. 
            solution = new CombinationIterator("chp", 1);
            result2 = solution.HasNext(); answer2 = true;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result1 = solution.Next(); answer1 = "c";
            Console.WriteLine($"{(result1 == answer1) + ",",-6} result: {result1}, answer: {answer1}");
            result2 = solution.HasNext(); answer2 = true;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result2 = solution.HasNext(); answer2 = true;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result1 = solution.Next(); answer1 = "h";
            Console.WriteLine($"{(result1 == answer1) + ",",-6} result: {result1}, answer: {answer1}");
            result1 = solution.Next(); answer1 = "p";
            Console.WriteLine($"{(result1 == answer1) + ",",-6} result: {result1}, answer: {answer1}");
            result2 = solution.HasNext(); answer2 = false;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result2 = solution.HasNext(); answer2 = false;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result2 = solution.HasNext(); answer2 = false;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
            result2 = solution.HasNext(); answer2 = false;
            Console.WriteLine($"{(result2 == answer2) + ",",-6} result: {result2}, answer: {answer2}");
        }
    }
}
