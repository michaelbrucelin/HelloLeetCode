using LeetCode.Utilses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0409
{
    public class Test0409
    {
        public void Test()
        {
            Interface0409 solution = new Solution0409();
            TreeNode root;
            IList<IList<int>> result, answer;
            int id = 0;

            // 1. 
            root = new TreeNode(2, new TreeNode(1), new TreeNode(3));
            answer = [[2, 1, 3], [2, 3, 1]];
            result = solution.BSTSequences(root);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result, false)}, answer: {Utils.ToString(answer, false)}");

            // 2. 
            root = new TreeNode(4, new TreeNode(1, null, new TreeNode(3, new TreeNode(2))));
            answer = [[4, 1, 3, 2]];
            result = solution.BSTSequences(root);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result, false)}, answer: {Utils.ToString(answer, false)}");

            // 3. 
            root = new TreeNode(3, new TreeNode(2, new TreeNode(1)), new TreeNode(5, new TreeNode(4)));
            answer = [[3, 2, 1, 5, 4], [3, 2, 5, 1, 4], [3, 2, 5, 4, 1], [3, 5, 2, 1, 4], [3, 5, 2, 4, 1], [3, 5, 4, 2, 1]];
            result = solution.BSTSequences(root);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result, false)}, answer: {Utils.ToString(answer, false)}");

            // 4. 
            string question = "0409", testcase = "04", arg = "answer";
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            path = Path.Combine(Directory.GetParent(path).Parent.Parent.FullName, @$"Interview\Interview{question}\TestCases\TestCase{question}");
            root = new TreeNode(5, new TreeNode(2, new TreeNode(1), new TreeNode(3, null, new TreeNode(4))), new TreeNode(9, new TreeNode(7, new TreeNode(6), new TreeNode(8))));
            answer = Utils.Str2NumArray_2d<int>(File.ReadAllText($"{path}_{testcase}_{arg}.txt"));
            result = solution.BSTSequences(root);
            Console.WriteLine($"{++id,2}: {Utils.CompareArray(result, answer) + ",",-6} result: {Utils.ToString(result, false)}, answer: {Utils.ToString(answer, false)}");
        }
    }
}
