using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0009
{
    public class Solution0009_oth : Interface0009
    {
        /// <summary>
        /// copy别人的代码，用来跑一下TestCase02的结果
        /// </summary>
        /// <param name="jump"></param>
        /// <returns></returns>
        public int MinJump(int[] jump)
        {
            var n = jump.Length;
            var dp = new int[n + 1];
            Array.Fill(dp, -1);
            var time = 0;
            dp[0] = 0;
            List<int> curlist = new List<int> { 0 };//already reach
            int curmax = 0;
            int lastmax = 0;
            while (true)
            {
                time++;
                List<int> nextlist = new List<int>();
                int nextmax = -1;
                foreach (var curindex in curlist)
                {
                    var gotoindex = curindex + jump[curindex];
                    if (gotoindex >= n)
                        return time;
                    else
                    {
                        nextlist.Add(gotoindex);
                        nextmax = Math.Max(nextmax, gotoindex);
                    }
                }

                for (var i = lastmax; i < curmax; i++)
                {
                    if (dp[i] == -1)
                        nextlist.Add(i);
                }
                lastmax = curmax;
                curlist = nextlist;
                curmax = nextmax;
            }
        }
    }
}
