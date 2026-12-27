using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1721
{
    public class Solution1721 : Interface1721
    {
        /// <summary>
        /// 遍历
        /// </summary>
        /// <param name="height"></param>
        /// <returns></returns>
        public int Trap(int[] height)
        {
            if (height.Length < 3) return 0;

            int result = 0, maxl = height[0], len = height.Length;
            int[] maxr = new int[len]; maxr[^1] = height[^1];
            for (int i = len - 2; i >= 0; i--) maxr[i] = Math.Max(height[i], maxr[i + 1]);
            for (int i = 1, h; i < len; i++)
            {
                maxl = Math.Max(maxl, height[i]);
                h = Math.Min(maxl, maxr[i]) - height[i];
                if (h > 0) result += h;
            }

            return result;
        }
    }
}
