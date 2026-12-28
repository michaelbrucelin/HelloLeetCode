using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2045
{
    public class Solution2045_2 : Interface2045
    {
        /// <summary>
        /// BFS模拟
        /// </summary>
        /// <param name="n"></param>
        /// <param name="edges"></param>
        /// <param name="time"></param>
        /// <param name="change"></param>
        /// <returns></returns>
        public int SecondMinimum(int n, int[][] edges, int time, int change)
        {
            List<int>[] graph = new List<int>[n + 1];
            for (int i = 1; i <= n; i++) graph[i] = [];
            foreach (int[] edge in edges) { graph[edge[0]].Add(edge[1]); graph[edge[1]].Add(edge[0]); }

            throw new NotImplementedException();
        }
    }
}
