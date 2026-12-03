using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0508
{
    public class Solution0508 : Interface0508
    {
        /// <summary>
        /// DFS + Hash
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public int[] FindFrequentTreeSum(TreeNode root)
        {
            if (root == null) return [];

            Dictionary<int, int> map = new Dictionary<int, int>();
            dfs(root, map);

            List<int> result = [];
            int max = 0;
            foreach (int sum in map.Keys) switch (map[sum] - max)
                {
                    case > 0:
                        result.Clear(); result.Add(sum); max = map[sum];
                        break;
                    case < 0:
                        break;
                    default:
                        result.Add(sum);
                        break;
                }

            return [.. result];

            static int dfs(TreeNode node, Dictionary<int, int> map)
            {
                if (node == null) return 0;

                int lsum = dfs(node.left, map);
                int rsum = dfs(node.right, map);
                int sum = node.val + lsum + rsum;
                if (map.TryGetValue(sum, out int cnt)) map[sum] = ++cnt; else map.Add(sum, 1);

                return sum;
            }
        }
    }
}
