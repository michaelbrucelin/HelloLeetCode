using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0916
{
    public class Solution0916 : Interface0916
    {
        /// <summary>
        /// 暴力查找
        /// 统计出words2中每个字母最高的使用频次，以及最大的长度，然后words1中每个单词与这组数据匹配即可
        /// </summary>
        /// <param name="words1"></param>
        /// <param name="words2"></param>
        /// <returns></returns>
        public IList<string> WordSubsets(string[] words1, string[] words2)
        {
            int[] cnts = new int[27], cnt = new int[26];  // cnts[26] 记录最大的长度
            foreach (string word in words2)
            {
                Array.Fill(cnt, 0);
                foreach (char c in word) cnt[c - 'a']++;
                for (int i = 0; i < 26; i++) cnts[i] = Math.Max(cnts[i], cnt[i]);
                cnts[26] = Math.Max(cnts[26], word.Length);
            }

            List<string> result = [];
            foreach (string word in words1) if (word.Length >= cnts[26])
                {
                    Array.Fill(cnt, 0);
                    foreach (char c in word) cnt[c - 'a']++;
                    for (int i = 0; i < 26; i++) if (cnt[i] < cnts[i]) goto CONTINUE;
                    result.Add(word);
                CONTINUE:;
                }

            return result;
        }
    }
}
