using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0029
{
    public class Test0029
    {
        public void Test()
        {
            Interface0029 solution = new Solution0029();
            int num, xPos, yPos;
            int result, answer;
            int id = 0;

            // 1. 
            num = 3; xPos = 0; yPos = 2;
            answer = 3;
            result = solution.OrchestraLayout(num, xPos, yPos);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            num = 4; xPos = 1; yPos = 2;
            answer = 5;
            result = solution.OrchestraLayout(num, xPos, yPos);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 3. 
            num = 971131546; xPos = 966980466; yPos = 531910024;
            answer = 3;
            result = solution.OrchestraLayout(num, xPos, yPos);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
