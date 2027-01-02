using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0040
{
    public class Solution0040 : Interface0040
    {
        /// <summary>
        /// 暴力枚举
        /// 使用二维前缀和加速
        /// </summary>
        /// <param name="matrix"></param>
        /// <returns></returns>
        public int MaximalRectangle(string[] matrix)
        {
            if (matrix.Length == 0 || matrix[0].Length == 0) return 0;

            int rcnt = matrix.Length, ccnt = matrix[0].Length;
            int[,] sums = new int[rcnt + 1, ccnt + 1];
            for (int r = 0; r < rcnt; r++) for (int c = 0; c < ccnt; c++)
                    sums[r + 1, c + 1] = sums[r + 1, c] + sums[r, c + 1] + matrix[r][c] - '0' - sums[r, c];
            if (sums[rcnt, ccnt] == 0) return 0;
            if (sums[rcnt, ccnt] == rcnt * ccnt) return rcnt * ccnt;

            int result = 1, sum;
            for (int r1 = 0; r1 < rcnt; r1++) for (int c1 = 0; c1 < ccnt; c1++)
                {
                    for (int r2 = r1; r2 < rcnt; r2++) for (int c2 = c1; c2 < ccnt; c2++)
                        {
                            sum = sums[r2 + 1, c2 + 1] - sums[r2 + 1, c1] - sums[r1, c2 + 1] + sums[r1, c1];
                            if ((r2 - r1 + 1) * (c2 - c1 + 1) == sum) result = Math.Max(result, sum);
                        }
                }

            return result;
        }
    }
}
