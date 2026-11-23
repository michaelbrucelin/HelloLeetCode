using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0052
{
    public class Test0052
    {
        public void Test()
        {
            Interface0052 solution = new Solution0052();
            TreeNode root; int[][] ops;
            int result, answer;
            int id = 0;

            // 1. 
            root = new TreeNode(1) { right = new TreeNode(2) { right = new TreeNode(3) { right = new TreeNode(4) { right = new TreeNode(5) } } } };
            ops = [[1, 2, 4], [1, 1, 3], [0, 3, 5]];
            answer = 2;
            result = solution.GetNumber(root, ops);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");

            // 2. 
            root = new TreeNode(4) { left = new TreeNode(2) { left = new TreeNode(1) }, right = new TreeNode(7) { left = new TreeNode(5) { right = new TreeNode(6) } } };
            ops = [[0, 2, 2], [1, 1, 5], [0, 4, 5], [1, 5, 7]];
            answer = 5;
            result = solution.GetNumber(root, ops);
            Console.WriteLine($"{++id,2}: {(result == answer) + ",",-6} result: {result}, answer: {answer}");
        }
    }
}
