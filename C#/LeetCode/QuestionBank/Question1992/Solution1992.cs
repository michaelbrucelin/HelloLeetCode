using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1992
{
    public class Solution1992 : Interface1992
    {
        /// <summary>
        /// 遍历
        /// 题目的约束要充分利用，题目保证了每一个结果都是矩形且相互之间不相邻
        /// 所以，找到一个1后，直接向右和向下扩展即可
        /// </summary>
        /// <param name="land"></param>
        /// <returns></returns>
        public int[][] FindFarmland(int[][] land)
        {
            List<int[]> result = [];
            int rcnt = land.Length, ccnt = land[0].Length;
            bool[,] mask = new bool[rcnt, ccnt];
            for (int r = 0, _r, _c; r < rcnt; r++) for (int c = 0; c < ccnt; c++) if (land[r][c] == 1 && !mask[r, c])
                    {
                        for (_r = r; _r < rcnt && land[_r][c] == 1; _r++) ;
                        for (_c = c; _c < ccnt && land[r][_c] == 1; _c++) ;
                        result.Add([r, c, _r - 1, _c - 1]);
                        for (int R = r; R < _r; R++) for (int C = c; C < _c; C++) mask[R, C] = true;
                    }

            return [.. result];
        }
    }
}
