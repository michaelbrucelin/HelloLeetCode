using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2088
{
    public class Solution2088 : Interface2088
    {
        /// <summary>
        /// 暴力查找
        /// 枚举顶点进行查找，预处理每一行的前缀和加速查找
        /// </summary>
        /// <param name="grid"></param>
        /// <returns></returns>
        public int CountPyramids(int[][] grid)
        {
            int result = 0, rcnt = grid.Length, ccnt = grid[0].Length;
            int[,] sums = new int[rcnt, ccnt + 1];
            for (int r = 0; r < rcnt; r++) for (int c = 0; c < ccnt; c++) sums[r, c + 1] = sums[r, c] + grid[r][c];
            for (int r = 0, i; r < rcnt; r++) for (int c = 1; c < ccnt; c++) if (grid[r][c] == 1)
                    {
                        // 正金字塔
                        i = 1;
                        while (r + i < rcnt && c - i >= 0 && c + i < ccnt && sums[r + i, c + i + 1] - sums[r + i, c - i] == i + i + 1) i++;
                        result += i - 1;
                        // 倒金字塔
                        i = 1;
                        while (r - i >= 0 && c - i >= 0 && c + i < ccnt && sums[r - i, c + i + 1] - sums[r - i, c - i] == i + i + 1) i++;
                        result += i - 1;
                    }

            return result;
        }
    }
}
