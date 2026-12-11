using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1613
{
    public class Solution1613 : Interface1613
    {
        /// <summary>
        /// 阅读理解
        /// 题目要求的是两个正方形都被平分，所以直线穿过两个正方形的中心
        /// </summary>
        /// <param name="square1"></param>
        /// <param name="square2"></param>
        /// <returns></returns>
        public double[] CutSquares(int[] square1, int[] square2)
        {
            double l1 = square1[2] / 2D, l2 = square2[2] / 2D;
            double x1 = square1[0] + l1, y1 = square1[1] + l1, x2 = square2[0] + l2, y2 = square2[1] + l2;
            if (x1 == x2) return [x1, Math.Min(y1 - l1, y2 - l2), x2, Math.Max(y1 + l1, y2 + l2)];
            if (y1 == y2) return [Math.Min(x1 - l1, x2 - l2), y1, Math.Max(x1 + l1, x2 + l2), y2];

            double k = 1D * (y2 - y1) / (x2 - x1);
            List<(double, double)> points;
            if (k >= -1 && k <= 1)
            {
                points = [(x1 - l1, y1 - l1 * k), (x1 + l1, y1 + l1 * k), (x2 - l2, y2 - l2 * k), (x2 + l2, y2 + l2 * k)];
            }
            else
            {
                points = [(x1 - l1 / k, y1 - l1), (x1 + l1 / k, y1 + l1), (x2 - l2 / k, y2 - l2), (x2 + l2 / k, y2 + l2)];
            }
            points.Sort((x, y) => Math.Sign(x.Item1 - y.Item1));

            return [points[0].Item1, points[0].Item2, points[^1].Item1, points[^1].Item2];
        }
    }
}
