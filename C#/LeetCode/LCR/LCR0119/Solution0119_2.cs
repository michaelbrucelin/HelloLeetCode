using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0119
{
    public class Solution0119_2 : Interface0119
    {
        /// <summary>
        /// Hash
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int LongestConsecutive(int[] nums)
        {
            if (nums.Length < 2) return nums.Length;

            HashSet<int> set = [.. nums];
            int result = 1, _result, num;
            while (set.Count > result)
            {
                _result = 1;
                num = set.First();
                set.Remove(num);
                for (int i = 1; set.Remove(num + i); i++) _result++;
                for (int i = 1; set.Remove(num - i); i++) _result++;
                result = Math.Max(result, _result);
            }

            return result;
        }
    }
}
