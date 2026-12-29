using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4048
{
    public class Solution4048 : Interface4048
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int CountSpecialIntegers(int[] nums)
        {
            int result = 0, len = nums.Length;
            Dictionary<int, List<int>> map = new Dictionary<int, List<int>>();
            for (int i = 0, num; i < len; i++)
            {
                if (map.TryGetValue(num = nums[i], out var list)) list.Add(i); else map.Add(num, [i]);
            }
            foreach (List<int> list in map.Values) if (list.Count == 3 && list[1] - list[0] == list[2] - list[1]) result++;

            return result;
        }
    }
}
