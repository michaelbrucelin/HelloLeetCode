using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3885
{
    /// <summary>
    /// Your EventManager object will be instantiated and called as such:
    /// EventManager obj = new EventManager(events);
    /// obj.UpdatePriority(eventId,newPriority);
    /// int param_2 = obj.PollHighest();
    /// </summary>
    public interface Interface3885
    {
        // public EventManager(int[][] events){ }

        public void UpdatePriority(int eventId, int newPriority);

        public int PollHighest();
    }
}
