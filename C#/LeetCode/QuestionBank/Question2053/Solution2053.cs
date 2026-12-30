using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2053
{
    public class Solution2053 : Interface2053
    {
        /// <summary>
        /// 哈希表
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public string KthDistinct(string[] arr, int k)
        {
            Dictionary<string, int> freq = new Dictionary<string, int>();
            for (int i = 0; i < arr.Length; i++) { freq.TryAdd(arr[i], 0); freq[arr[i]]++; }

            for (int i = 0; i < arr.Length; i++)
            {
                if (freq[arr[i]] == 1) k--;
                if (k == 0) return arr[i];
            }

            return string.Empty;
        }
    }
}
