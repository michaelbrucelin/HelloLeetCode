using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0405
{
    public class Solution0405 : Interface0405
    {
        /// <summary>
        /// 中序遍历
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public bool IsValidBST(TreeNode root)
        {
            long last = long.MinValue;
            return dfs(root, ref last);

            static bool dfs(TreeNode node, ref long last)
            {
                if (node == null) return true;
                if (!dfs(node.left, ref last)) return false;
                if (node.val <= last) return false;
                last = node.val;
                return dfs(node.right, ref last);
            }
        }
    }
}
