using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0052
{
    public class Solution0052_err : Interface0052
    {
        /// <summary>
        /// 差分数组
        /// 
        /// 想错了，与差分数组没关系，只要考虑最后一次操作的颜色，所以倒序遍历合并区间即可
        /// </summary>
        /// <param name="root"></param>
        /// <param name="ops"></param>
        /// <returns></returns>
        public int GetNumber(TreeNode root, int[][] ops)
        {
            List<int> tree = [];
            dfs(root, tree);
            int cnt = tree.Count;
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 0; i < cnt; i++) map.Add(tree[i], i);
            int[] diff = new int[cnt + 1];
            foreach (int[] opt in ops)
            {

            }

            throw new NotImplementedException();

            static void dfs(TreeNode node, List<int> list)
            {
                if (node == null) return;
                dfs(node.left, list);
                list.Add(node.val);
                dfs(node.right, list);
            }
        }
    }
}
