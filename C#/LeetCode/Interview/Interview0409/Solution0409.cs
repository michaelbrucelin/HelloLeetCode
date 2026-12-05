using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0409
{
    public class Solution0409 : Interface0409
    {
        /// <summary>
        /// BFS
        /// 遍历所有的可能
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public IList<IList<int>> BSTSequences(TreeNode root)
        {
            if (root == null) return [[]];

            List<IList<int>> result = new List<IList<int>>();
            Stack<(List<TreeNode>, List<int>)> stack = new Stack<(List<TreeNode>, List<int>)>();
            stack.Push(([root], []));
            List<TreeNode> tree; List<int> list; int cnt;
            while (stack.Count > 0)
            {
                (tree, list) = stack.Pop();
                if ((cnt = tree.Count) == 0) result.Add(list);
                else for (int i = 0; i < cnt; i++)
                    {
                        List<int> _list = [.. list, tree[i].val];
                        List<TreeNode> _tree = [];
                        if (tree[i].left != null) _tree.Add(tree[i].left);
                        if (tree[i].right != null) _tree.Add(tree[i].right);
                        for (int j = 0; j < i; j++) _tree.Add(tree[j]);
                        for (int j = i + 1; j < cnt; j++) _tree.Add(tree[j]);
                        stack.Push((_tree, _list));
                    }
            }

            return result;
        }
    }
}
