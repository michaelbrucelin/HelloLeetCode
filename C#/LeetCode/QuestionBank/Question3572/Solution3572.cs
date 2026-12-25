using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3572
{
    public class Solution3572 : Interface3572
    {
        /// <summary>
        /// Hash
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public int MaxSumDistinctTriplet(int[] x, int[] y)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 0, num, len = x.Length; i < len; i++)
            {
                if (map.TryGetValue(num = x[i], out int val)) map[num] = Math.Max(val, y[i]); else map.Add(num, y[i]);
            }
            if (map.Count < 3) return -1;

            int[] z = [int.MinValue, int.MinValue, int.MinValue];
            foreach (int num in map.Values)
            {
                if (num > z[0]) { z[2] = z[1]; z[1] = z[0]; z[0] = num; }
                else if (num > z[1]) { z[2] = z[1]; z[1] = num; }
                else if (num > z[2]) { z[2] = num; }
            }

            return z[0] + z[1] + z[2];
        }
    }
}
