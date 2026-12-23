using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0919
{
    public class Solution0919
    {
    }

    /// <summary>
    /// BFS
    /// </summary>
    public class CBTInserter : Interface0919
    {
        public CBTInserter(TreeNode root)
        {
            queue = new Queue<TreeNode>();
            this.root = root;

            Queue<TreeNode> _queue = new Queue<TreeNode>();
            _queue.Enqueue(root);
            TreeNode ptr;
            while (_queue.Count > 0)
            {
                ptr = _queue.Dequeue();
                queue.Enqueue(ptr);
                if (ptr.left != null) _queue.Enqueue(ptr.left);
                if (ptr.right != null) _queue.Enqueue(ptr.right);
            }

            last = queue.Dequeue();
            while (last.right != null) last = queue.Dequeue();
        }

        private Queue<TreeNode> queue;
        private TreeNode root, last;

        public int Insert(int val)
        {
            if (last.left == null)
            {
                queue.Enqueue(last.left = new TreeNode(val));
                return last.val;
            }

            int result = last.val;
            queue.Enqueue(last.right = new TreeNode(val));
            last = queue.Dequeue();
            return result;
        }

        public TreeNode Get_root()
        {
            return root;
        }
    }
}
