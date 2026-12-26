using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1286
{
    public class Solution1286
    {
    }

    /// <summary>
    /// 回溯
    /// </summary>
    public class CombinationIterator : Interface1286
    {
        public CombinationIterator(string characters, int combinationLength)
        {
            buffer = new char[combinationLength];
            for (int i = 0; i < combinationLength; i++) buffer[i] = characters[i];
            map = new int[26];
            for (int i = characters.Length - 1; i >= 0; i--) map[characters[i] - 'a'] = i;
            chars = characters;
            ids = 0;
            cnt = 1;
            for (int i = combinationLength, j = characters.Length; i > 0; i--, j--) cnt *= j;
            for (int i = combinationLength; i > 0; i--) cnt /= i;
        }

        private char[] buffer;
        private int[] map;
        private string chars;
        private long ids, cnt;

        public string Next()
        {
            string result = new string(buffer);
            if (++ids < cnt)
            {
                int pb = buffer.Length, pc = -1;  // pb->buffer, pc->chars
                while (--pb >= 0)
                {
                    pc = map[buffer[pb] - 'a'] + 1;
                    if (chars.Length - pc >= buffer.Length - pb) goto ENDLOOP;
                }
            ENDLOOP:;
                while (pb < buffer.Length) buffer[pb++] = chars[pc++];
            }
            return result;
        }

        public bool HasNext()
        {
            return ids < cnt;
        }
    }
}
