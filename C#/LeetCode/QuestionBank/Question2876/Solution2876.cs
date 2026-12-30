using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2876
{
    public class Solution2876 : Interface2876
    {
        /// <summary>
        /// Hash + 队列
        /// 例如： 1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 3
        ///        从顶点1开始，将每个顶点入Hash与队列，如果Hash中已经存在（这里为3），停止
        ///        此时，Hash中有9个值，那么1的结果为9，2的结果为8，3是产生重复的顶点，所以3-9的结果全都为7
        /// 注意，要从入度为0的顶点开始计算，以及余下的环
        /// </summary>
        /// <param name="edges"></param>
        /// <returns></returns>
        public int[] CountVisitedNodes(IList<int> edges)
        {
            int n = edges.Count;
            int[] incnt = new int[n];
            for (int i = 0; i < n; i++) incnt[edges[i]]++;
            List<int> starts = [];
            for (int i = 0; i < n; i++) if (incnt[i] == 0) starts.Add(i);

            int[] result = new int[n];
            Queue<int> queue = new Queue<int>();
            int x, y, cnt;
            foreach (int start in starts)
            {
                x = start;
                while (result[x] == 0) { result[x] = -1; queue.Enqueue(x); x = edges[x]; }  // result当Hash用，所以置为-1
                cnt = queue.Count;
                if (result[x] != -1)
                {
                    while (queue.Count > 0) result[queue.Dequeue()] = result[x] + cnt--;
                }
                else
                {
                    while ((y = queue.Dequeue()) != x) result[y] = cnt--;
                    result[y] = cnt;
                    while (queue.Count > 0) result[queue.Dequeue()] = cnt;
                }
            }
            for (int i = 0; i < n; i++) if (result[i] == 0)
                {
                    x = i;
                    while (result[x] == 0) { result[x] = -1; queue.Enqueue(x); x = edges[x]; }  // result当Hash用，所以置为-1
                    cnt = queue.Count;
                    while (queue.Count > 0) result[queue.Dequeue()] = cnt;
                }

            return result;
        }
    }
}
