using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3829
{
    /// <summary>
    /// Your RideSharingSystem object will be instantiated and called as such:
    /// RideSharingSystem obj = new RideSharingSystem();
    /// obj.AddRider(riderId);
    /// obj.AddDriver(driverId);
    /// int[] param_3 = obj.MatchDriverWithRider();
    /// obj.CancelRider(riderId);
    /// </summary>
    public interface Interface3829
    {
        // public RideSharingSystem(){ }

        public void AddRider(int riderId);

        public void AddDriver(int driverId);

        public int[] MatchDriverWithRider();

        public void CancelRider(int riderId);
    }
}
