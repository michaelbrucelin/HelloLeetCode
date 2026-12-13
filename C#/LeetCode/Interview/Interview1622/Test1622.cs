using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1622
{
    public class Test1622
    {
        public void Test()
        {
            Interface1622 solution = new Solution1622();
            int K;
            IList<string> result, answer;
            int id = 0;

            // 1. 
            K = 0;
            answer = ["R"];
            result = solution.PrintKMoves(K);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 2. 
            K = 2;
            answer = ["_X", "LX"];
            result = solution.PrintKMoves(K);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 3. 
            K = 5;
            answer = ["_U", "X_", "XX"];
            result = solution.PrintKMoves(K);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");
        }
    }
}
