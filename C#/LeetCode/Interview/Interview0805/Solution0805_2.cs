using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0805
{
    public class Solution0805_2 : Interface0805
    {
        /// <summary>
        /// 分治
        /// </summary>
        /// <param name="A"></param>
        /// <param name="B"></param>
        /// <returns></returns>
        public int Multiply(int A, int B)
        {
            if (B == 1) return A;
            int x = Multiply(A, B >> 1);
            return (x << 1) + ((B & 1) != 0 ? A : 0);
        }

        public int Multiply2(int A, int B)
        {
            if (A < B) (A, B) = (B, A);  // 小驱动大
            return dc(A, B);

            static int dc(int A, int B)  // 之所以再创建个函数递归，不使用Multiply()自身递归是因为不需要再递归内部重置“小驱动大”
            {
                if (B == 1) return A;
                int x = dc(A, B >> 1);
                return (x << 1) + ((B & 1) != 0 ? A : 0);
            }
        }
    }
}
