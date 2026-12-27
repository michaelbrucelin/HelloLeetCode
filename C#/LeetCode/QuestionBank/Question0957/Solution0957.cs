using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0957
{
    public class Solution0957 : Interface0957
    {
        /// <summary>
        /// 模拟
        /// 总共8个牢房，也就是说最多 2^8 = 256 种状态就会出现循环
        /// </summary>
        /// <param name="cells"></param>
        /// <param name="n"></param>
        /// <returns></returns>
        public int[] PrisonAfterNDays(int[] cells, int n)
        {
            List<int[]> list = new List<int[]>();
            Dictionary<int, int> map = new Dictionary<int, int>();
            int key = 0, idx = 0;
            int[] _cells = new int[8];
            for (int i = 0; i < 8; i++) key = (key << 1) | cells[i];
            while (!map.ContainsKey(key) && idx <= n)
            {
                list.Add([.. cells]);
                map.Add(key, idx++);

                Array.Fill(_cells, 0);
                for (int i = 1; i < 7; i++) if (cells[i - 1] == cells[i + 1]) _cells[i] = 1;
                Array.Copy(_cells, cells, 8);
                key = 0;
                for (int i = 0; i < 8; i++) key = (key << 1) | cells[i];
            }
            if (n < list.Count) return list[n];

            int loop_start = map[key], loop_len = list.Count - loop_start;
            n = (n - list.Count) % loop_len;
            return list[loop_start + n];
        }
    }
}
