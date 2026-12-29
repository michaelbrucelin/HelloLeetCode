using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3530
{
    public class Solution3530_tle : Interface3530
    {
        /// <summary>
        /// DFS
        /// 先暴力写出来，然后再考虑记忆化或者DP，回溯之类的优化
        /// 
        /// 逻辑没问题，轻松TLE，参考测试用例05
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

            int result = 0;
            dfs(n, incnt, nexts, score, 1, 0, ref result);
            return result;

            static void dfs(int n, int[] incnt, List<int>[] nexts, int[] score, int idx, int scored, ref int scorest)
            {
                if (idx > n) { scorest = Math.Max(scorest, scored); return; }
                List<int> in0 = [];
                for (int i = 0; i < n; i++) if (incnt[i] == 0) in0.Add(i);
                foreach (int id in in0)
                {
                    int[] _incnt = [.. incnt]; _incnt[id] = -1;
                    foreach (int _next in nexts[id]) _incnt[_next]--;
                    dfs(n, _incnt, nexts, score, idx + 1, scored + score[id] * idx, ref scorest);
                }
            }
        }

        /// <summary>
        /// 逻辑同MaxProfit()，改为有返回值版本，为记忆化做准备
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

            return dfs(n, incnt, nexts, score, 1);

            static int dfs(int n, int[] incnt, List<int>[] nexts, int[] score, int idx)
            {
                if (idx > n) return 0;

                int scorest = 0;
                List<int> in0 = [];
                for (int i = 0; i < n; i++) if (incnt[i] == 0) in0.Add(i);
                foreach (int id in in0)
                {
                    int[] _incnt = [.. incnt]; _incnt[id] = -1;
                    foreach (int _next in nexts[id]) _incnt[_next]--;
                    scorest = Math.Max(scorest, score[id] * idx + dfs(n, _incnt, nexts, score, idx + 1));
                }

                return scorest;
            }
        }
    }
}
