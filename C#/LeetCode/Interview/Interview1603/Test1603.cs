using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1603
{
    public class Test1603
    {
        public void Test()
        {
            Interface1603 solution = new Solution1603();
            int[] start1, end1, start2, end2;
            double[] result, answer;
            int id = 0;

            // 1. 
            start1 = [0, 0]; end1 = [1, 0]; start2 = [1, 1]; end2 = [0, -1];
            answer = [0.5, 0];
            result = solution.Intersection(start1, end1, start2, end2);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 2. 
            start1 = [0, 0]; end1 = [3, 3]; start2 = [1, 1]; end2 = [2, 2];
            answer = [1, 1];
            result = solution.Intersection(start1, end1, start2, end2);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");

            // 3. 
            start1 = [0, 0]; end1 = [1, 1]; start2 = [1, 0]; end2 = [2, 1];
            answer = [];
            result = solution.Intersection(start1, end1, start2, end2);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result)}, answer: {Utils.ToString(answer)}");
        }
    }
}
