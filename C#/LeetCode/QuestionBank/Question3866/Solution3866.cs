using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3866
{
    public class Solution3866 : Interface3866
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int FirstUniqueEven(int[] nums)
        {
            Queue<int> queue = new Queue<int>();
            int[] map = new int[101];             // Dictionary<int, int> map = new Dictionary<int, int>();
            foreach (int num in nums) if ((num & 1) != 1) { queue.Enqueue(num); map[num]++; }
            int x;
            while (queue.Count > 0) if (map[x = queue.Dequeue()] == 1) return x;

            return -1;
        }
    }
}
