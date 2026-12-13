using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1008
{
    public class Solution1008 : Interface1008
    {
        /// <summary>
        /// 递归
        /// </summary>
        /// <param name="preorder"></param>
        /// <returns></returns>
        public TreeNode BstFromPreorder(int[] preorder)
        {
            if (preorder.Length == 0) return null;
            return rec(preorder, 0, preorder.Length - 1);

            static TreeNode rec(int[] preorder, int left, int right)
            {
                if (left > right) return null;
                TreeNode node = new TreeNode(preorder[left]);
                int mid = left;
                while (++mid <= right && preorder[mid] < preorder[left]) ;
                node.left = rec(preorder, left + 1, mid - 1);
                node.right = rec(preorder, mid, right);

                return node;
            }
        }
    }
}
