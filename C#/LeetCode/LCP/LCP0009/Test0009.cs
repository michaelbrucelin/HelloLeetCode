using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0009
{
    public class Test0009
    {
        public void Test()
        {
            Interface0009 solution = new Solution0009();
            int[] jump;
            int result, answer;
            int id = 0;

            // 1. 
            jump = [2, 5, 1, 1, 1, 1];
            answer = 3;
            result = solution.MinJump(jump);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            string question = "0009", testcase = "02", arg = "jump";
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            path = Path.Combine(Directory.GetParent(path).Parent.Parent.FullName, @$"LCP\LCP{question}\TestCases\TestCase{question}");
            jump = Utils.Str2NumArray<int>(File.ReadAllText($"{path}_{testcase}_{arg}.txt"));
            answer = 133;
            result = solution.MinJump(jump);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
