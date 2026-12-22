using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2227
{
    public class Solution2227_2
    {
    }

    /// <summary>
    /// 逻辑同Solution2227，解密过程可以Trie<int>优化，回溯查找
    /// </summary>
    public class Encrypter_2 : Interface2227
    {
        public Encrypter_2(char[] keys, string[] values, string[] dictionary)
        {
            this.keys = new Dictionary<char, int>();
            this.values = values;
            this.map = new Dictionary<string, List<char>>();
            this.set = new HashSet<string>();
            this.builder = new StringBuilder();
            for (int i = 0, len = keys.Length; i < len; i++)
            {
                this.keys.Add(keys[i], i);
                if (map.TryGetValue(values[i], out var list)) list.Add(keys[i]); else map.Add(values[i], [keys[i]]);
            }
            foreach (string s in dictionary) set.Add(s);
        }

        private Dictionary<char, int> keys;
        private string[] values;
        private Dictionary<string, List<char>> map;
        private HashSet<string> set;
        private StringBuilder builder;

        public string Encrypt(string word1)
        {
            builder.Clear();
            foreach (char c in word1) if (keys.TryGetValue(c, out int id)) builder.Append(values[id]); else return "";

            return builder.ToString();
        }

        public int Decrypt(string word2)
        {
            int result = 0, len = word2.Length;
            Queue<string> queue = new Queue<string>(); queue.Enqueue("");
            List<string> list = new List<string>();
            string s, _s;
            for (int i = 1, cnt; i < len; i += 2)
            {
                s = word2[(i - 1)..(i + 1)];
                if (map.TryGetValue(s, out var _list))
                {
                    cnt = queue.Count;
                    for (int j = 0; j < cnt; j++)
                    {
                        _s = queue.Dequeue();
                        foreach (char _c in _list) queue.Enqueue($"{_s}{_c}");
                    }
                }
                else return 0;
            }

            while (queue.Count > 0) if (set.Contains(queue.Dequeue())) result++;
            return result;
        }
    }
}
