using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1381
{
    public class Test1381
    {
        public void Test()
        {
            Interface1381 solution;
            int result, answer;
            int id = 0;

            // 1. 
            solution = new CustomStack(3);
            solution.Push(1);
            solution.Push(2);
            result = solution.Pop(); answer = 2;
            Console.WriteLine($"{(result == answer) + ",",-6} result: {result}, answer: {answer}");
            solution.Push(2);
            solution.Push(3);
            solution.Push(4);
            solution.Increment(5, 100);
            solution.Increment(2, 100);
            result = solution.Pop(); answer = 103;
            Console.WriteLine($"{(result == answer) + ",",-6} result: {result}, answer: {answer}");
            result = solution.Pop(); answer = 202;
            Console.WriteLine($"{(result == answer) + ",",-6} result: {result}, answer: {answer}");
            result = solution.Pop(); answer = 201;
            Console.WriteLine($"{(result == answer) + ",",-6} result: {result}, answer: {answer}");
            result = solution.Pop(); answer = -1;
            Console.WriteLine($"{(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
