using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2124
{
    public class Solution2124 : Interface2124
    {
        /// <summary>
        /// 遍历
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool CheckString(string s)
        {
            bool has_b = false; char c;
            for (int i = 0, len = s.Length; i < len; i++)
            {
                c = s[i];
                switch (c)
                {
                    case 'a':
                        if (has_b) return false;
                        break;
                    case 'b':
                        has_b = true;
                        break;
                    default:
                        throw new Exception("logic error.");
                }
            }

            return true;
        }
    }
}
