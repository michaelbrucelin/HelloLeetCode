using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1009
{
    public class Solution1009 : Interface1009
    {
        /// <summary>
        /// 二叉搜索树
        /// 从matrix的右上角开始查找，如果target比较小，一定在左侧，如果target比较大，一定在下方
        /// </summary>
        /// <param name="matrix"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool SearchMatrix(int[][] matrix, int target)
        {
            if (matrix.Length == 0 || matrix[0].Length == 0) return false;

            int pr = 0, pc = matrix[0].Length - 1, rcnt = matrix.Length;
            while (pr < rcnt && pc >= 0) switch (matrix[pr][pc] - target)
                {
                    case > 0: pc--; break;
                    case < 0: pr++; break;
                    default: return true;
                }

            return false;
        }
    }
}
