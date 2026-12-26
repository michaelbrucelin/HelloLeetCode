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
    /// 逻辑同Solution2227，解密过程使用Trie<int>优化
    /// </summary>
    public class Encrypter_2 : Interface2227
    {
        public Encrypter_2(char[] keys, string[] values, string[] dictionary)
        {
            this.keys = new int[26]; Array.Fill(this.keys, -1);
            this.values = values;
            this.map = new Dictionary<string, List<char>>();
            this.trie = new Trie();
            this.builder = new StringBuilder();
            for (int i = 0, len = keys.Length; i < len; i++)
            {
                this.keys[keys[i] - 'a'] = i;
                if (map.TryGetValue(values[i], out var list)) list.Add(keys[i]); else map.Add(values[i], [keys[i]]);
            }
            foreach (string s in dictionary) trie.Add(s);
        }

        private int[] keys;
        private string[] values;
        private Dictionary<string, List<char>> map;
        private Trie trie;
        private StringBuilder builder;

        public string Encrypt(string word1)
        {
            builder.Clear();
            foreach (char c in word1) if (keys[c - 'a'] != -1) builder.Append(values[keys[c - 'a']]); else return "";

            return builder.ToString();
        }

        public int Decrypt(string word2)
        {
            int result = 0, len = word2.Length;
            Queue<(string, Trie)> queue = new Queue<(string, Trie)>(); queue.Enqueue(("", trie));
            Trie _trie;
            string s, _s;
            for (int i = 1, cnt; i < len; i += 2)
            {
                s = word2[(i - 1)..(i + 1)];
                if (map.TryGetValue(s, out var list))
                {
                    cnt = queue.Count;
                    for (int j = 0; j < cnt; j++)
                    {
                        (_s, _trie) = queue.Dequeue();
                        foreach (char _c in list) if (_trie.Children[_c - 'a'] != null) queue.Enqueue(($"{_s}{_c}", _trie.Children[_c - 'a']));
                    }
                }
                else return 0;
            }

            while (queue.Count > 0) if (queue.Dequeue().Item2.IsEnd) result++;
            return result;
        }

        public class Trie
        {
            public Trie()
            {
                Children = new Trie[26];
                IsEnd = false;
            }

            public Trie[] Children;
            public bool IsEnd;

            public void Add(string word)
            {
                Trie ptr = this;
                int idx;
                foreach (char c in word)
                {
                    if (ptr.Children[idx = c - 'a'] == null) ptr.Children[idx] = new Trie();
                    ptr = ptr.Children[idx];
                }
                ptr.IsEnd = true;
            }
        }
    }
}
