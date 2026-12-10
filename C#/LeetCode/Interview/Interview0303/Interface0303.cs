using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0303
{
    /// <summary>
    /// Your StackOfPlates object will be instantiated and called as such:
    /// StackOfPlates obj = new StackOfPlates(cap);
    /// obj.Push(val);
    /// int param_2 = obj.Pop();
    /// int param_3 = obj.PopAt(index);
    /// </summary>
    public interface Interface0303
    {
        // public StackOfPlates(int cap){ }

        public void Push(int val);

        public int Pop();

        public int PopAt(int index);
    }
}
