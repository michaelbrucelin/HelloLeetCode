using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3790
{
    public class Solution3790 : Interface3790
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="k"></param>
        /// <returns></returns>
        public int MinAllOneMultiple(int k)
        {
            // if (k == 1) return 1;                     // 题目限定 k > 1
            if ((k & 1) != 1 || k % 10 == 5) return -1;

            HashSet<int> visited = [];
            int result = 1, rem = 1;
            while (visited.Add(rem))
            {
                if (rem == 0) return result;
                rem = (rem * 10 + 1) % k;
                result++;
            }

            return -1;
        }
    }
}
