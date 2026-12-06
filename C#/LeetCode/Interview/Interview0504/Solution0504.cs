using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0504
{
    public class Solution0504 : Interface0504
    {
        /// <summary>
        /// 模拟
        /// 略大，从右向左找01，然后替换为10，然后将10右边的低位中的1全部移到最右端即可，例如： 1 111100
        ///                                                                                --> 10 001111
        /// 略小，从低位向高位找第一个0，找到之后继续找第一个1(id1)，则处理这一部分即可
        ///       将id1上的1与右边最高位的0(id0)互换，然后低于id0的位上，然后所有低位的1都移动到高位的0上，例如：10 10 00011
        ///                                                                                                  --> 10 01 11000
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public int[] FindClosedNumbers(int num)
        {
            int[] result = [-1, -1];
            int[] bits1 = new int[31], bits2 = new int[31];
            int id = 0;
            while (num > 0) { bits1[id] = bits2[id] = num & 1; num >>= 1; id++; }

            // 略大
            int x, y;
            for (int i = 1; i < 31; i++) if (bits1[i] == 0 && bits1[i - 1] == 1)
                {
                    (bits1[i], bits1[i - 1]) = (1, 0);
                    for (int pl = i - 2, pr = 0; pl > pr; pl--, pr++)
                    {
                        while (pl >= 0 && bits1[pl] == 0) pl--;
                        if (pl == -1) break;
                        while (pr < pl && bits1[pr] == 1) pr++;
                        if (pr >= pl) break;
                        (bits1[pl], bits1[pr]) = (bits1[pr], bits1[pl]);
                    }
                    x = 1; y = 0;
                    for (int j = 0; j < 31; j++) { y += x * bits1[j]; x <<= 1; }
                    result[0] = y;
                    break;
                }

            // 略小
            int p0 = 0;
            while (p0 < 31 && bits2[p0] == 1) p0++;
            if (p0 == 31) return result;
            int p1 = p0 + 1;
            while (p1 < 31) if (bits2[p1] == 0) p0 = p1++; else break;
            if (p1 == 31) return result;
            (bits2[p1], bits2[p0]) = (bits2[p0], bits2[p1]);
            for (int pl = p0 - 1, pr = 0; pl > pr; pl--, pr++)
            {
                while (pl >= 0 && bits2[pl] == 1) pl--;
                if (pl == -1) break;
                while (pr < pl && bits2[pr] == 0) pr++;
                if (pr >= pl) break;
                (bits2[pl], bits2[pr]) = (bits2[pr], bits2[pl]);
            }
            x = 1; y = 0;
            for (int j = 0; j < 31; j++) { y += x * bits2[j]; x <<= 1; }
            result[1] = y;

            return result;
        }
    }
}
