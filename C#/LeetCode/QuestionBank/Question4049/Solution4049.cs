using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4049
{
    public class Solution4049 : Interface4049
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
            foreach (List<int> list in map.Values) if (list.Count >= 3)
                {
                    for (int i = 2, t = list[1] - list[0], cnt = list.Count; i < cnt; i++) if (list[i] - list[i - 1] != t) goto CONTINUE;
                    result++;
                CONTINUE:;
                }

            return result;
        }
    }
}
