using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3815
{
    /// <summary>
    /// Your AuctionSystem object will be instantiated and called as such:
    /// AuctionSystem obj = new AuctionSystem();
    /// obj.AddBid(userId,itemId,bidAmount);
    /// obj.UpdateBid(userId,itemId,newAmount);
    /// obj.RemoveBid(userId,itemId);
    /// int param_4 = obj.GetHighestBidder(itemId);
    /// </summary>
    public interface Interface3815
    {
        // public AuctionSystem(){ }

        public void AddBid(int userId, int itemId, int bidAmount);

        public void UpdateBid(int userId, int itemId, int newAmount);

        public void RemoveBid(int userId, int itemId);

        public int GetHighestBidder(int itemId);
    }
}
