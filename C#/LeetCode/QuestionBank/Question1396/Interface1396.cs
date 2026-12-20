using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1396
{
    /// <summary>
    /// Your UndergroundSystem object will be instantiated and called as such:
    /// UndergroundSystem obj = new UndergroundSystem();
    /// obj.CheckIn(id,stationName,t);
    /// obj.CheckOut(id,stationName,t);
    /// double param_3 = obj.GetAverageTime(startStation,endStation);
    /// </summary>
    public interface Interface1396
    {
        // public UndergroundSystem(){ }

        public void CheckIn(int id, string stationName, int t);

        public void CheckOut(int id, string stationName, int t);

        public double GetAverageTime(string startStation, string endStation);
    }
}
