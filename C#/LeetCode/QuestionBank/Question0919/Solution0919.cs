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
            _queue = new Queue<TreeNode>();
            this.root = root;
        }

        private Queue<TreeNode> queue, _queue;
        private TreeNode root, last;

        public int Insert(int val)
        {
            throw new NotImplementedException();
        }

        public TreeNode Get_root()
        {
            return root;
        }

        private void Init(TreeNode root)
        {
            last = root;
        }
    }
}
