using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0105
{
    public class Solution0105 : Interface0105
    {
        /// <summary>
        /// 分类讨论
        /// 如果长度相等，最多一次替换
        /// 如果长度相差1，最多一次删除
        /// 其他情况，无解
        /// </summary>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public bool OneEditAway(string first, string second)
        {
            int len1 = first.Length, len2 = second.Length;
            if (Math.Abs(len1 - len2) > 1) return false;

            int cnt = 0;
            if (len1 == len2)
            {
                for (int i = 0; i < len1; i++)
                {
                    if (first[i] != second[i]) cnt++;
                    if (cnt > 1) return false;
                }
                return true;
            }

            if (len1 < len2) (first, second, len1, len2) = (second, first, len2, len1);
            int p = len2;
            for (int i = 0; i < len2; i++) if (second[i] != first[i]) { p = i; break; }
            if (p == len2) return true;
            for (int i = p; i < len2; i++) if (second[i] != first[i + 1]) return false;
            return true;
        }
    }
}
