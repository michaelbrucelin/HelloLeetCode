using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1381
{
    public class Solution1381
    {
    }

    /// <summary>
    /// 懒更新
    /// 使用一个数组记录更新，取值的时候再更新
    /// 例如
    /// Increment(int 10, int 5);  Increment(int 15, int 8);  Increment(int 5, int 100);    Increment(int 16, int 8);
    /// 数组记录为 [0,0,0,0,0,100,0,0,0,0,5,0,0,0,0,8,8]
    /// 取值的时候，如果取栈顶为第16个值，数组变为
    ///            [0,0,0,0,0,100,0,0,0,0,5,0,0,0,0,16,0]
    /// </summary>
    public class CustomStack : Interface1381
    {
        public CustomStack(int maxSize)
        {
            stack = new Stack<int>();
            incs = new int[1001];      // 题目限定k <= 1000
            size = maxSize;
        }

        private Stack<int> stack;
        private int size;
        private int[] incs;

        public void Push(int x)
        {
            if (stack.Count < size) stack.Push(x);
        }

        public int Pop()
        {
            if (stack.Count == 0) return -1;

            int cnt = stack.Count;
            int result = stack.Pop() + incs[cnt];
            incs[cnt - 1] += incs[cnt];
            incs[cnt] = 0;

            return result;
        }

        public void Increment(int k, int val)
        {
            incs[Math.Min(k, stack.Count)] += val;
        }
    }
}
