using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3530
{
    public class Solution3530_2 : Interface3530
    {
        /// <summary>
        /// DFS + 记忆化搜索
        /// 在Solution3530基础上进行优化，没有本质变化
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
                for (int id = 0; id < n; id++) if (incnt[id] == 0)
                    {
                        incnt[id] = -1;
                        foreach (int _next in nexts[id]) incnt[_next]--;
                        scorest = Math.Max(scorest, score[id] * idx + dfs(n, incnt, nexts, score, idx + 1, mask | (1 << id), memory));
                        incnt[id] = 0;
                        foreach (int _next in nexts[id]) incnt[_next]++;
                    }
                memory.Add(mask, scorest);

                return scorest;
            }
        }

        /// <summary>
        /// 逻辑同MaxProfit()，将Hash改为数组试一下
        /// 
        /// 勉强通过了，还是数组快
        /// </summary>
        /// <param name="n"></param>
        /// <param name="edges"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        public int MaxProfit2(int n, int[][] edges, int[] score)
        {
            int[] incnt = new int[n];                   // 记录入度数量
            List<int>[] nexts = new List<int>[n];       // 记录下一个顶点
            for (int i = 0; i < n; i++) nexts[i] = [];
            foreach (int[] edge in edges) { nexts[edge[0]].Add(edge[1]); incnt[edge[1]]++; }

            int[] memory = new int[1 << n];
            Array.Fill(memory, -1);
            return dfs(n, incnt, nexts, score, 1, 0, memory);

            static int dfs(int n, int[] incnt, List<int>[] nexts, int[] score, int idx, int mask, int[] memory)
            {
                if (idx > n) return 0;
                if (memory[mask] != -1) return memory[mask];

                int scorest = 0;
                for (int id = 0; id < n; id++) if (incnt[id] == 0)
                    {
                        incnt[id] = -1;
                        foreach (int _next in nexts[id]) incnt[_next]--;
                        scorest = Math.Max(scorest, score[id] * idx + dfs(n, incnt, nexts, score, idx + 1, mask | (1 << id), memory));
                        incnt[id] = 0;
                        foreach (int _next in nexts[id]) incnt[_next]++;
                    }
                memory[mask] = scorest;

                return scorest;
            }
        }
    }
}
