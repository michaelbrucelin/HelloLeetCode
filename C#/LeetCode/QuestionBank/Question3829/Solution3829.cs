using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3829
{
    public class Solution3829
    {
    }

    /// <summary>
    /// 队列 + 懒删除 模拟
    /// </summary>
    public class RideSharingSystem : Interface3829
    {
        public RideSharingSystem()
        {
            riders = new Queue<int>();
            drivers = new Queue<int>();
            waiters = new HashSet<int>();
        }

        private Queue<int> riders, drivers;
        private HashSet<int> waiters;

        public void AddRider(int riderId)
        {
            riders.Enqueue(riderId);
            waiters.Add(riderId);
        }

        public void AddDriver(int driverId)
        {
            drivers.Enqueue(driverId);
        }

        public int[] MatchDriverWithRider()
        {
            if (drivers.Count == 0) return [-1, -1];
            while (riders.Count > 0 && !waiters.Contains(riders.Peek())) riders.Dequeue();
            if (riders.Count == 0) return [-1, -1];

            return [drivers.Dequeue(), riders.Dequeue()];
        }

        public void CancelRider(int riderId)
        {
            waiters.Remove(riderId);
        }
    }
}
