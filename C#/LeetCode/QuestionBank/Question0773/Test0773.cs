using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0773
{
    public class Test0773
    {
        public void Test()
        {
            Interface0773 solution = new Solution0773();
            int[][] board;
            int result, answer;
            int id = 0;

            // 1. 
            board = [[1, 2, 3], [4, 0, 5]];
            answer = 1;
            result = solution.SlidingPuzzle(board);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            board = [[1, 2, 3], [5, 4, 0]];
            answer = -1;
            result = solution.SlidingPuzzle(board);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            board = [[4, 1, 2], [5, 0, 3]];
            answer = 5;
            result = solution.SlidingPuzzle(board);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
