using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0005
{
    public class Solution0005 : Interface0005
    {
        /// <summary>
        /// 映射 + 线段树/树状数组
        /// 首先将树先序遍历，转换为线性表，并记录每个节点的“右兄弟”节点，则节点到“右兄弟”节点之间就是以此节点为根的子树的全部节点
        /// </summary>
        /// <param name="n"></param>
        /// <param name="leadership"></param>
        /// <param name="operations"></param>
        /// <returns></returns>
        public int[] bonus(int n, int[][] leadership, int[][] operations)
        {
            throw new NotImplementedException();
        }
    }
}
