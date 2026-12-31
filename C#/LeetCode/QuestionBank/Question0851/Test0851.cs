using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0851
{
    public class Test0851
    {
        public void Test()
        {
            Interface0851 solution = new Solution0851();
            int[][] richer; int[] quiet;
            int[] result, answer;
            int id = 0;

            // 1. 
            richer = [[1, 0], [2, 1], [3, 1], [3, 7], [4, 3], [5, 3], [6, 3]]; quiet = [3, 2, 5, 4, 6, 1, 7, 0];
            answer = [5, 5, 2, 5, 4, 5, 6, 7];
            result = solution.LoudAndRich(richer, quiet);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 2. 
            richer = []; quiet = [0];
            answer = [0];
            result = solution.LoudAndRich(richer, quiet);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 3. 
            string question = "0851", testcase = "03", arg = "richer";
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            path = Path.Combine(Directory.GetParent(path).Parent.Parent.FullName, @$"QuestionBank\Question{question}\TestCases\TestCase{question}");
            richer = Utils.Str2NumArray_2d<int>(File.ReadAllText($"{path}_{testcase}_{arg}.txt"));
            quiet = [17, 33, 29, 39, 41, 10, 1, 19, 5, 8, 18, 15, 7, 25, 45, 48, 35, 28, 34, 22, 31, 36, 27, 47, 42, 43, 14, 49, 20, 9, 16, 40, 44, 32, 13, 24, 4, 21, 30, 11, 0, 46, 38, 2, 12, 6, 37, 23, 3, 26];
            answer = [0, 1, 0, 0, 4, 5, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 40, 40, 40, 40, 40, 40, 40, 40, 40, 40];
            result = solution.LoudAndRich(richer, quiet);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");
        }
    }
}
