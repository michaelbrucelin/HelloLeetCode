using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0040
{
    public class Solution0040_2 : Interface0040
    {
        /// <summary>
        /// DP + 单调栈
        /// 每一列通过DP计算向上连续1的数量，每一行通过单调栈，计算左侧“边界”与右侧“边界”
        /// </summary>
        /// <param name="matrix"></param>
        /// <returns></returns>
        public int MaximalRectangle(string[] matrix)
        {
            if (matrix.Length == 0 || matrix[0].Length == 0) return 0;

            int rcnt = matrix.Length, ccnt = matrix[0].Length;
            int[,] height = new int[rcnt, ccnt], lrange = new int[rcnt, ccnt], rrange = new int[rcnt, ccnt];
            for (int c = 0; c < ccnt; c++) height[0, c] = matrix[0][c] - '0';
            for (int c = 0; c < ccnt; c++) for (int r = 1; r < rcnt; r++) height[r, c] = matrix[r][c] == '1' ? height[r - 1, c] + 1 : 0;
            Stack<int> stack = new Stack<int>();
            for (int r = 0; r < rcnt; r++)
            {
                stack.Clear();
                for (int c = 0; c < ccnt; c++)
                {
                    lrange[r, c] = c;
                    if (height[r, c] == 0) { stack.Clear(); stack.Push(c); continue; }
                    while (stack.Count > 0 && height[r, stack.Peek()] >= height[r, c]) lrange[r, c] = lrange[r, stack.Pop()];
                    if (stack.Count == 0) lrange[r, c] = 0;
                    stack.Push(c);
                }
                stack.Clear();
                for (int c = ccnt - 1; c >= 0; c--)
                {
                    rrange[r, c] = c;
                    if (height[r, c] == 0) { stack.Clear(); stack.Push(c); continue; }
                    while (stack.Count > 0 && height[r, stack.Peek()] >= height[r, c]) rrange[r, c] = rrange[r, stack.Pop()];
                    if (stack.Count == 0) rrange[r, c] = ccnt - 1;
                    stack.Push(c);
                }
            }

            int result = 0;
            for (int r = 0; r < rcnt; r++) for (int c = 0; c < ccnt; c++) result = Math.Max(result, height[r, c] * (rrange[r, c] - lrange[r, c] + 1));
            return result;
        }
    }
}
