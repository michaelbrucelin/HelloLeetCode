using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0297
{
    /// <summary>
    /// Your Codec object will be instantiated and called as such:
    /// Codec ser = new Codec();
    /// Codec deser = new Codec();
    /// TreeNode ans = deser.deserialize(ser.serialize(root));
    /// </summary>
    public interface Interface0297
    {
        // Encodes a tree to a single string.
        public string serialize(TreeNode root);

        // Decodes your encoded data to tree.
        public TreeNode deserialize(string data);
    }
}
