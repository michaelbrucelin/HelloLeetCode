using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2227
{
    public class Solution2227_4
    {
    }

    /// <summary>
    /// 逻辑同Solution2227_3，解密过程改为回溯
    /// </summary>
    public class Encrypter_4 : Interface2227
    {
        public Encrypter_4(char[] keys, string[] values, string[] dictionary)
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
            int result = 0;
            backtrack(word2, 1, trie, ref result);
            return result;
        }

        private void backtrack(string word, int idx, Trie trie, ref int count)
        {
            if (idx > word.Length) { if (trie.IsEnd) count++; return; }
            string s = word[(idx - 1)..(idx + 1)];
            if (map.TryGetValue(s, out var list)) foreach (char c in list)
                {
                    if (trie.Children[c - 'a'] != null) backtrack(word, idx + 2, trie.Children[c - 'a'], ref count);
                }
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
