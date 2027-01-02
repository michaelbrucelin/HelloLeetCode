using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1361
{
    public class Solution1361 : Interface1361
    {
        /// <summary>
        /// 计数
        /// 总共n-1条边，其中一个顶点入度为0，其余每个顶点入度为1
        /// 然后从入度为0的点bfs，如果能找到所有的点即可
        /// </summary>
        /// <param name="n"></param>
        /// <param name="leftChild"></param>
        /// <param name="rightChild"></param>
        /// <returns></returns>
        public bool ValidateBinaryTreeNodes(int n, int[] leftChild, int[] rightChild)
        {
            int[] incnt = new int[n];
            int cnt = 0;
            for (int i = 0, x; i < n; i++)
            {
                x = leftChild[i];
                if (x != -1)
                {
                    if (++cnt == n) return false;
                    if (++incnt[x] == 2) return false;
                }
                x = rightChild[i];
                if (x != -1)
                {
                    if (++cnt == n) return false;
                    if (++incnt[x] == 2) return false;
                }
            }
            if (cnt != n - 1) return false;
            int root = -1; cnt = 0;
            for (int i = 0; i < n; i++) if (incnt[i] == 0) { root = i; break; }
            dfs(root, leftChild, rightChild, ref cnt);
            return cnt == n;

            static void dfs(int node, int[] left, int[] right, ref int cnt)
            {
                if (node == -1) return;
                cnt++;
                dfs(left[node], left, right, ref cnt);
                dfs(right[node], left, right, ref cnt);
            }
        }
    }
}
