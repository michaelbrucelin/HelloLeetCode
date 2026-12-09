using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0805
{
    public class Solution0805 : Interface0805
    {
        /// <summary>
        /// 快速加
        /// </summary>
        /// <param name="A"></param>
        /// <param name="B"></param>
        /// <returns></returns>
        public int Multiply(int A, int B)
        {
            if (A < B) (A, B) = (B, A);  // 小驱动大，连加B个A
            int result = 0, unit = A;
            while (B > 0)
            {
                if ((B & 1) != 0) result += unit;
                B >>= 1;
                unit <<= 1;
            }

            return result;
        }
    }
}
