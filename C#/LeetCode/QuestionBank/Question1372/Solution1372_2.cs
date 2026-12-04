using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1372
{
    public class Solution1372_2 : Interface1372
    {
        /// <summary>
        /// BFS
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public int LongestZigZag(TreeNode root)
        {
            if (root == null) return 0;

            int result = 0;
            Queue<(TreeNode, int, int)> queue = new Queue<(TreeNode, int, int)>();
            queue.Enqueue((root, 0, 0));
            queue.Enqueue((root, 1, 0));
            TreeNode node; int dir, cnt;
            while (queue.Count > 0)
            {
                (node, dir, cnt) = queue.Dequeue();
                if (dir == 0)
                {
                    if (node.right != null) queue.Enqueue((node.right, 1, cnt + 1)); else result = Math.Max(result, cnt);
                    if (node.left != null) queue.Enqueue((node.left, 0, 1));
                }
                else
                {
                    if (node.left != null) queue.Enqueue((node.left, 0, cnt + 1)); else result = Math.Max(result, cnt);
                    if (node.right != null) queue.Enqueue((node.right, 1, 1));
                }
            }

            return result;
        }
    }
}
