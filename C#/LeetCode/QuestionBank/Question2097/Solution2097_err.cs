using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2097
{
    public class Solution2097_err : Interface2097
    {
        /// <summary>
        /// 一笔画
        /// 
        /// 逻辑错误，参考测试用例3 4 5，再一次印证了没有验证证明的贪心都是耍流氓
        /// </summary>
        /// <param name="pairs"></param>
        /// <returns></returns>
        public int[][] ValidArrangement(int[][] pairs)
        {
            Dictionary<int, List<int[]>> head = [];
            Dictionary<int, int> tail = [];
            int key;
            foreach (int[] pair in pairs)
            {
                key = pair[0];
                if (head.TryGetValue(key, out var _list)) _list.Add(pair); else head.Add(key, [pair]);
                key = pair[1];
                if (tail.TryGetValue(key, out var _cnt)) tail[key] = ++_cnt; else tail.Add(key, 1);
            }

            int ptr = head.Keys.First();
            foreach (int x in head.Keys) if (!tail.TryGetValue(x, out int _cnt) || _cnt < head[x].Count) { ptr = x; break; }  // 题目保证有解，所以至多一个
            foreach (int x in tail.Keys) if (!head.TryGetValue(x, out List<int[]> _list) || _list.Count < tail[x])
                {
                    foreach (List<int[]> __list in head.Values)
                    {
                        for (int i = __list.Count - 1; i > 0; i--) if (__list[i][1] == x)
                            {
                                (__list[0], __list[i]) = (__list[i], __list[0]);
                                goto CONTINUE;
                            }
                        CONTINUE:;
                    }
                    break;                                                                                                    // 题目保证有解，所以至多一个
                }

            int id = -1, len = pairs.Length;
            int[][] result = new int[len][];
            while (++id < len)
            {
                result[id] = head[ptr][^1];
                head[ptr].RemoveAt(head[ptr].Count - 1);
                ptr = result[id][1];
            }

            return result;
        }
    }
}
