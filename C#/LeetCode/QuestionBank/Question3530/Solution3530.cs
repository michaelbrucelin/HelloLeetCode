using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3530
{
    public class Solution3530 : Interface3530
    {
        /// <summary>
        /// DFS + 记忆化搜索
        /// 在Solution3530_tle基础上进行优化
        /// 
        /// 逻辑没问题，依然TLE，仍可优化，这里就先不做了，参考测试用例06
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

            Dictionary<int, int> memory = new Dictionary<int, int>();
            return dfs(n, incnt, nexts, score, 1, 0, memory);

            static int dfs(int n, int[] incnt, List<int>[] nexts, int[] score, int idx, int mask, Dictionary<int, int> memory)
            {
                if (idx > n) return 0;
                if (memory.TryGetValue(mask, out int val)) return val;

                int scorest = 0;
                List<int> in0 = [];
                for (int i = 0; i < n; i++) if (incnt[i] == 0) in0.Add(i);
                foreach (int id in in0)
                {
                    int[] _incnt = [.. incnt]; _incnt[id] = -1;
                    foreach (int _next in nexts[id]) _incnt[_next]--;
                    scorest = Math.Max(scorest, score[id] * idx + dfs(n, _incnt, nexts, score, idx + 1, mask | (1 << id), memory));
                }
                memory.Add(mask, scorest);

                return scorest;
            }
        }
    }
}
