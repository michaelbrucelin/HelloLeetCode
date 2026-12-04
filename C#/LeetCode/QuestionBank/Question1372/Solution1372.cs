using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1372
{
    public class Solution1372 : Interface1372
    {
        /// <summary>
        /// DFS
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public int LongestZigZag(TreeNode root)
        {
            if (root == null) return 0;

            int result = 0;
            dfs(root, 0, 0, ref result);
            dfs(root, 1, 0, ref result);

            return result;

            static void dfs(TreeNode node, int dir, int cnt, ref int maxcnt)
            {
                if (dir == 0)
                {
                    if (node.right != null) dfs(node.right, 1, cnt + 1, ref maxcnt); else maxcnt = Math.Max(maxcnt, cnt);
                    if (node.left != null) dfs(node.left, 0, 1, ref maxcnt);
                }
                else
                {
                    if (node.left != null) dfs(node.left, 0, cnt + 1, ref maxcnt); else maxcnt = Math.Max(maxcnt, cnt);
                    if (node.right != null) dfs(node.right, 1, 1, ref maxcnt);
                }
            }
        }
    }
}
