using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3709
{
    /// <summary>
    /// Your ExamTracker object will be instantiated and called as such:
    /// ExamTracker obj = new ExamTracker();
    /// obj.Record(time,score);
    /// long param_2 = obj.TotalScore(startTime,endTime);
    /// </summary>
    public interface Interface3709
    {
        // public ExamTracker(){ }

        public void Record(int time, int score);

        public long TotalScore(int startTime, int endTime);
    }
}
