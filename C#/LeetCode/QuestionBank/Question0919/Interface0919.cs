using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0919
{
    /// <summary>
    /// Your CBTInserter object will be instantiated and called as such:
    /// CBTInserter obj = new CBTInserter(root);
    /// int param_1 = obj.Insert(val);
    /// TreeNode param_2 = obj.Get_root();
    /// </summary>
    public interface Interface0919
    {
        // public CBTInserter(TreeNode root){ }

        public int Insert(int val);

        public TreeNode Get_root();
    }
}
