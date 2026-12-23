using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2262
{
    public class Solution2262_2 : Interface2262
    {
        /// <summary>
        /// 贡献法
        /// 每个子字符串中相同字符的得分由第一个贡献，那么每个字符的贡献左侧到前面相同字符，右侧贡献到最后
        /// 例如
        ///  a    b    b    c    a
        /// 0,4  1,3  0,2  3,1  3,0
        ///  5    8    3    8    4
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public long AppealSum(string s)
        {
            long result = 0; int len = s.Length;
            int[] pos = new int[26];
            Array.Fill(pos, -1);
            for (int i = 0, j; i < len; i++)
            {
                j = s[i] - 'a';
                result += 1L * (i - pos[j]) * (len - i);
                pos[j] = i;
            }

            return result;
        }
    }
}
