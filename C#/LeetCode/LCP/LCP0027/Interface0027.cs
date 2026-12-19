using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0027
{
    /// <summary>
    /// Your BlackBox object will be instantiated and called as such:
    /// BlackBox obj = new BlackBox(n, m);
    /// int param_1 = obj.Open(index,direction);
    /// obj.Close(index);
    /// </summary>
    public interface Interface0027
    {
        // public BlackBox(int n, int m){ }

        public int Open(int index, int direction);

        public void Close(int index);
    }
}
