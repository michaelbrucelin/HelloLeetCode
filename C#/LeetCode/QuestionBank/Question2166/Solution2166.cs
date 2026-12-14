using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2166
{
    public class Solution2166
    {
    }

    /// <summary>
    /// 模拟
    /// </summary>
    public class Bitset : Interface2166
    {
        public Bitset(int size)
        {
            len = (size + 63) >> 6;
            bitset = new long[len];
            this.size = size;
            cnt1 = 0;
        }

        private int size, cnt1, len;
        private long[] bitset;

        public void Fix(int idx)
        {
            int id1 = idx / 64, id2 = idx % 64;
            cnt1 += 1 - (int)((bitset[id1] >> id2) & 1);
            bitset[id1] |= 1L << id2;
        }

        public void Unfix(int idx)
        {
            int id1 = idx / 64, id2 = idx % 64;
            cnt1 -= (int)((bitset[id1] >> id2) & 1);
            bitset[id1] &= ~(1L << id2);
        }

        public void Flip()
        {
            for (int i = 0; i < len; i++) bitset[i] = ~bitset[i];
            cnt1 = size - cnt1;
        }

        public bool All()
        {
            return cnt1 == size;
        }

        public bool One()
        {
            return cnt1 > 0;
        }

        public int Count()
        {
            return cnt1;
        }

        public string ToString()
        {
            char[] buffer = new char[size];
            int id = 0;
            for (int i = 0; i < len; i++) for (int j = 0; j < 64 && id < size; j++)
                {
                    buffer[id++] = (char)(((bitset[i] >> j) & 1) + '0');
                }

            return new string(buffer);
        }
    }
}
