using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0029
{
    public class Solution0029 : Interface0029
    {
        /// <summary>
        /// 模拟，计数取余
        /// </summary>
        /// <param name="num"></param>
        /// <param name="xPos"></param>
        /// <param name="yPos"></param>
        /// <returns></returns>
        public int OrchestraLayout(int num, int xPos, int yPos)
        {
            int n = Math.Min(Math.Min(xPos, yPos), Math.Min(num - xPos, num - yPos) - 1);  // 外侧有n圈
            long cnt = (1L * (num - n) * n) << 2;                                          // 外侧n圈有多少个点，等差数列
            long edge = num - n - n - 1;
            if (xPos == n)                 // 在所在圈的上边
            {
                cnt += yPos + 1 - n;
            }
            else if (num - yPos - 1 == n)  // 在所在圈的右边
            {
                cnt += edge + xPos + 1 - n;
            }
            else if (num - xPos - 1 == n)  // 在所在圈的下边
            {
                cnt += edge + edge + num - n - yPos;
            }
            else if (yPos == n)            // 在所在圈的左边
            {
                cnt += edge + edge + edge + num - n - xPos;
            }

            int mod = (int)(cnt % 9);
            return mod != 0 ? mod : 9;
        }
    }
}
