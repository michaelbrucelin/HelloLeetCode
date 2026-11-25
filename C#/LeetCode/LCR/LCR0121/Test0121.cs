using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0121
{
    public class Test0121
    {
        public void Test()
        {
            Interface0121 solution = new Solution0121();
            int[][] plants; int target;
            bool result, answer;
            int id = 0;

            // 1. 
            plants = [[2, 3, 6, 8], [4, 5, 8, 9], [5, 9, 10, 12]]; target = 8;
            answer = true;
            result = solution.FindTargetIn2DPlants(plants, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            plants = [[1, 3, 5], [2, 5, 7]]; target = 4;
            answer = false;
            result = solution.FindTargetIn2DPlants(plants, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            plants = [[1, 4, 7, 11, 15], [2, 5, 8, 12, 19], [3, 6, 9, 16, 22], [10, 13, 14, 17, 24], [18, 21, 23, 26, 30]]; target = 20;
            answer = false;
            result = solution.FindTargetIn2DPlants(plants, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 4. 
            plants = []; target = 0;
            answer = false;
            result = solution.FindTargetIn2DPlants(plants, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 5. 
            plants = [[5, 6, 10, 14], [6, 10, 13, 18], [10, 13, 18, 19]]; target = 14;
            answer = true;
            result = solution.FindTargetIn2DPlants(plants, target);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
