using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3530
{
    public class Test3530
    {
        public void Test()
        {
            Interface3530 solurion = new Solution3530_2();
            int n; int[][] edges; int[] score;
            int result, answer;
            int id = 0;

            // 1. 
            n = 2; edges = [[0, 1]]; score = [2, 3];
            answer = 8;
            result = solurion.MaxProfit(n, edges, score);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            n = 3; edges = [[0, 1], [0, 2]]; score = [1, 6, 3];
            answer = 25;
            result = solurion.MaxProfit(n, edges, score);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            n = 5; edges = [[1, 2], [0, 3], [1, 4], [2, 3], [1, 3]]; score = [50913, 47946, 97391, 27488, 69147];
            answer = 897632;
            result = solurion.MaxProfit(n, edges, score);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 4. 
            n = 3; edges = [[1, 2]]; score = [4, 5, 1];
            answer = 19;
            result = solurion.MaxProfit(n, edges, score);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 5. 
            n = 11; edges = []; score = [80328, 3172, 23538, 12282, 42919, 42516, 20617, 92616, 40792, 92810, 30134];
            answer = 3890147;
            result = solurion.MaxProfit(n, edges, score);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 6. 
            n = 22; edges = []; score = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22];
            answer = 3795;
            result = solurion.MaxProfit(n, edges, score);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
