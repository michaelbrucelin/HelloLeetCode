using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2086
{
    public class Solution2086 : Interface2086
    {
        /// <summary>
        /// 贪心
        /// </summary>
        /// <param name="hamsters"></param>
        /// <returns></returns>
        public int MinimumBuckets(string hamsters)
        {
            int result = 0, p = -1, len = hamsters.Length;
            char[] chars = hamsters.ToCharArray();
            while (++p < len)
            {
                switch (chars[p])
                {
                    case '.': break;
                    case '+': break;
                    case 'H':
                        if ((p - 1 == -1 || chars[p - 1] == 'H') && (p + 1 == len || chars[p + 1] == 'H')) return -1;
                        if (p - 1 >= 0 && chars[p - 1] == '+') break;
                        if (p + 1 < len && chars[p + 1] == '.') { chars[p + 1] = '+'; result++; break; }
                        chars[p - 1] = '+'; result++;
                        break;
                    default: break;
                }
            }

            return result;
        }
    }
}
