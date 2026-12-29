using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3530
{
    public class Solution3530_err : Interface3530
    {
        /// <summary>
        /// 小顶堆 + 懒删除
        /// 按入度+值为优先级，入堆
        /// 
        /// 逻辑错误，局部最优不代表全局最优，参考测试用例03与04，再一次证明没有严格证明的贪心不可靠
        /// </summary>
        /// <param name="n"></param>
        /// <param name="edges"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        public int MaxProfit(int n, int[][] edges, int[] score)
        {
            int[] incnt = new int[n];                   // 记录入度数量
            List<int>[] nexts = new List<int>[n];       // 记录下一个顶点
            for (int i = 0; i < n; i++) nexts[i] = [];
            foreach (int[] edge in edges) { nexts[edge[0]].Add(edge[1]); incnt[edge[1]]++; }
            Comparer<(int, int)> comparer = Comparer<(int, int)>.Create((x, y) => x.Item1 != y.Item1 ? x.Item1 - y.Item1 : x.Item2 - y.Item2);
            PriorityQueue<(int, int), (int, int)> minpq = new PriorityQueue<(int, int), (int, int)>(comparer);
            for (int i = 0; i < n; i++) minpq.Enqueue((i, incnt[i]), (incnt[i], score[i]));

            int result = 0, idx = 0, nid, cnt;
            while (++idx <= n)
            {
                do { (nid, cnt) = minpq.Dequeue(); } while (cnt != incnt[nid]);
                result += idx * score[nid];
                foreach (int next in nexts[nid])
                {
                    incnt[next]--;
                    minpq.Enqueue((next, incnt[next]), (incnt[next], score[next]));
                }
            }

            return result;
        }
    }
}
