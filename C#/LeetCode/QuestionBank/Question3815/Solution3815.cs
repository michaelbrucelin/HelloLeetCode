using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3815
{
    public class Solution3815
    {
    }

    /// <summary>
    /// 堆 + Hash 模拟
    /// </summary>
    public class AuctionSystem : Interface3815
    {
        public AuctionSystem()
        {
            comparer = Comparer<(int, int)>.Create((x, y) => x.Item2 != y.Item2 ? y.Item2 - x.Item2 : y.Item1 - x.Item1);
            info = new Dictionary<int, PriorityQueue<(int, int), (int, int)>>();
            bids = new Dictionary<int, Dictionary<int, int>>();
        }

        private Comparer<(int, int)> comparer;
        private Dictionary<int, PriorityQueue<(int, int), (int, int)>> info;
        private Dictionary<int, Dictionary<int, int>> bids;

        public void AddBid(int userId, int itemId, int bidAmount)
        {
            info.TryAdd(itemId, new PriorityQueue<(int, int), (int, int)>(comparer));
            info[itemId].Enqueue((userId, bidAmount), (userId, bidAmount));
            bids.TryAdd(itemId, new Dictionary<int, int>());
            if (!bids[itemId].TryAdd(userId, bidAmount)) bids[itemId][userId] = bidAmount;
        }

        public void UpdateBid(int userId, int itemId, int newAmount)
        {
            info[itemId].Enqueue((userId, newAmount), (userId, newAmount));
            bids[itemId][userId] = newAmount;
        }

        public void RemoveBid(int userId, int itemId)
        {
            bids[itemId].Remove(userId);
        }

        public int GetHighestBidder(int itemId)
        {
            int user, amount;
            if (info.TryGetValue(itemId, out var maxpq)) while (maxpq.Count > 0)
                {
                    (user, amount) = maxpq.Peek();
                    if (bids[itemId].TryGetValue(user, out int _amount) && _amount == amount) return user; else maxpq.Dequeue();
                }
            return -1;
        }
    }
}
