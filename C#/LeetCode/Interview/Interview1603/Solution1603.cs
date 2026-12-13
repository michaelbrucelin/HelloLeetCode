using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1603
{
    public class Solution1603 : Interface1603
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="start1"></param>
        /// <param name="end1"></param>
        /// <param name="start2"></param>
        /// <param name="end2"></param>
        /// <returns></returns>
        public double[] Intersection(int[] start1, int[] end1, int[] start2, int[] end2)
        {
            int x1 = start1[0], y1 = start1[1], x2 = end1[0], y2 = end1[1];
            int X1 = start2[0], Y1 = start2[1], X2 = end2[0], Y2 = end2[1];
            if ((x1 > x2) || (x1 == x2 && y1 > y2)) (x1, y1, x2, y2) = (x2, y2, x1, y1);
            if ((X1 > X2) || (X1 == X2 && Y1 > Y2)) (X1, Y1, X2, Y2) = (X2, Y2, X1, Y1);

            if (x1 == x2 && X1 == X2) return (x1 == X1 && !(y2 < Y1 || Y2 < y1)) ? [x1, Math.Max(y1, Y1)] : [];
            if (x1 == x2) (x1, y1, x2, y2, X1, Y1, X2, Y2) = (X1, Y1, X2, Y2, x1, y1, x2, y2);
            if (X1 == X2)
            {
                double Y = 1D * (X1 - x1) * (y2 - y1) / (x2 - x1) + y1;
                return (Y >= Y1 && Y <= Y2) ? [X1, Y] : [];
            }

            double k = 1D * (y2 - y1) / (x2 - x1), K = 1D * (Y2 - Y1) / (X2 - X1);
            if (k == K)
            {
                double y = y1 - k * x1, Y = Y1 - k * X1;
                return (y == Y && !(x2 < X1 || X2 < x1)) ? (x1 >= X1 ? [x1, y1] : [X1, Y1]) : [];
            }

            double b = y1 - k * x1, B = Y1 - K * X1;
            double x0 = (b - B) / (K - k);
            double y0 = k * x0 + b;

            return (x0 >= x1 && x0 <= x2 && x0 >= X1 && x0 <= X2) ? [x0, y0] : [];
        }
    }
}
