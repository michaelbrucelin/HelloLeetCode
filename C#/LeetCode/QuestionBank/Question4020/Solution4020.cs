using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question4020
{
    public class Solution4020 : Interface4020
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="n"></param>
        /// <param name="requests"></param>
        /// <returns></returns>
        public int ElevatorRequests(int n, int[] requests)
        {
            if (requests.Length == 0) return 0;

            int result = requests[0];
            for (int i = 1, len = requests.Length; i < len; i++) result += Math.Abs(requests[i] - requests[i - 1]);

            return result;
        }
    }
}
