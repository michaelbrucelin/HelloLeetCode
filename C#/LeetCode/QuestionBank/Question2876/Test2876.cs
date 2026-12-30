using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2876
{
    public class Test2876
    {
        public void Test()
        {
            Interface2876 solution = new Solution2876();
            IList<int> edges;
            int[] result, answer;
            int id = 0;

            // 1. 
            edges = [1, 2, 0, 0];
            answer = [3, 3, 3, 4];
            result = solution.CountVisitedNodes(edges);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 2. 
            edges = [1, 2, 3, 4, 0];
            answer = [5, 5, 5, 5, 5];
            result = solution.CountVisitedNodes(edges);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 3. 
            edges = [7, 0, 7, 0, 5, 3, 3, 0];
            answer = [2, 3, 3, 3, 5, 4, 4, 2];
            result = solution.CountVisitedNodes(edges);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 4. 
            edges = [2, 3, 0, 1];
            answer = [2, 2, 2, 2];
            result = solution.CountVisitedNodes(edges);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");
        }
    }
}
