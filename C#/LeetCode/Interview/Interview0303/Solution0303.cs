using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0303
{
    public class Solution0303
    {
    }

    public class StackOfPlates : Interface0303
    {
        public StackOfPlates(int cap)
        {
            stack = [];
            this.cap = cap;
        }

        private List<Stack<int>> stack;
        private int cap;

        public void Push(int val)
        {
            if (cap <= 0) return;
            if (stack.Count == 0) stack.Add([]);
            int id = stack.Count - 1;
            if (stack[id].Count == cap) { stack.Add([]); id++; }
            stack[id].Push(val);
        }

        public int Pop()
        {
            if (cap <= 0) return -1;
            int id = stack.Count - 1;
            while (id >= 0 && stack[id].Count == 0) stack.RemoveAt(id--);
            if (id == -1) return -1;
            int val = stack[id].Pop();
            while (id >= 0 && stack[id].Count == 0) stack.RemoveAt(id--);
            return val;
        }

        public int PopAt(int index)
        {
            if (cap <= 0) return -1;
            if (index >= stack.Count || stack[index].Count == 0) return -1;
            int val = stack[index].Pop();
            if (stack[index].Count == 0) stack.RemoveAt(index);
            return val;
        }
    }
}
