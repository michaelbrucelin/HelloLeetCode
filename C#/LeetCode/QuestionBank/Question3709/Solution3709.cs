using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3709
{
    public class Solution3709
    {
    }

    /// <summary>
    /// 前缀和 + 二分查找
    /// </summary>
    public class ExamTracker : Interface3709
    {
        public ExamTracker()
        {
            sums = [0];
            times = [-1];
        }

        private List<long> sums;
        private List<int> times;

        public void Record(int time, int score)
        {
            sums.Add(sums[^1] + score);
            times.Add(time);
        }

        public long TotalScore(int startTime, int endTime)
        {
            int left = -1, right = -1;
            int lo = 0, hi = times.Count - 1, mid;
            while (lo <= hi)
            {
                mid = lo + ((hi - lo) >> 1);
                if (times[mid] < startTime) { left = mid; lo = mid + 1; } else hi = mid - 1;
            }
            lo = left; hi = times.Count - 1;
            while (lo <= hi)
            {
                mid = lo + ((hi - lo) >> 1);
                if (times[mid] <= endTime) { right = mid; lo = mid + 1; } else hi = mid - 1;
            }

            return sums[right] - sums[left];
        }
    }
}
