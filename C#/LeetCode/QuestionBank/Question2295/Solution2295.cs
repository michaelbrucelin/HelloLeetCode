using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2295
{
    public class Solution2295 : Interface2295
    {

        /// <summary>
        /// Hash
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="operations"></param>
        /// <returns></returns>
        public int[] ArrayChange(int[] nums, int[][] operations)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 0, len = nums.Length; i < len; i++) map.Add(nums[i], i);
            foreach (int[] x in operations)
            {
                nums[map[x[0]]] = x[1];
                map.Add(x[1], map[x[0]]);
                map.Remove(x[0]);
            }

            return nums;
        }
    }
}
