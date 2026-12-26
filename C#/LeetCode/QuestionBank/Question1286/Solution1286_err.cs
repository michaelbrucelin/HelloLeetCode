using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1286
{
    public class Solution1286_err
    {
    }

    /// <summary>
    /// 模拟
    /// 找下一个字符串时，最后一个字符找下一个更大的字符即可
    /// 如果最后一个字符已经是最大的了，那么倒数第2个字符找下一个最大的，最后一个字符从最小开始找
    /// 如果倒数第2个字符已经是最大的了，那么倒数第3个字符找下一个最大的，倒数第2个字符从最小开始找，最后一个字符从最小开始找
    /// ... ...
    /// 
    /// 题目理解错了，题目要的是“组合”，我这里写的是排列
    /// </summary>
    public class CombinationIterator_err : Interface1286
    {
        public CombinationIterator_err(string characters, int combinationLength)
        {
            buffer = new char[combinationLength];
            mask = new bool[26];
            for (int i = 0; i < combinationLength; i++) { buffer[i] = characters[i]; mask[buffer[i] - 'a'] = true; }
            map = new int[26];
            for (int i = characters.Length - 1; i >= 0; i--) map[characters[i] - 'a'] = i;
            chars = characters;
            ids = 0;
            cnt = 1;
            for (int i = combinationLength, j = characters.Length; i > 0; i--, j--) cnt *= j;
        }

        private char[] buffer;
        private bool[] mask;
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
                    for (pc = map[buffer[pb] - 'a']; pc < chars.Length; pc++) if (!mask[chars[pc] - 'a']) goto ENDLOOP;
                    mask[buffer[pb] - 'a'] = false;
                }
            ENDLOOP:;
                mask[buffer[pb] - 'a'] = false; buffer[pb] = chars[pc]; mask[buffer[pb] - 'a'] = true;
                pc = 0;
                while (++pb < buffer.Length) for (; pc < chars.Length; pc++) if (!mask[chars[pc] - 'a'])
                        {
                            buffer[pb] = chars[pc]; mask[buffer[pb] - 'a'] = true; break;
                        }
            }
            return result;
        }

        public bool HasNext()
        {
            return ids < cnt;
        }
    }
}
