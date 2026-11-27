using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3946
{
    public class Solution3946_err : Interface3946
    {
        /// <summary>
        /// 贪心
        /// 买最便宜的就对了，问题是每件物品的第一次购买，有赠品，所以每件物品有两个价格，第一件的价格与其它件的价格
        /// O(n^2)可以预处理出每件物品的第一件的价格
        /// 
        /// 逻辑错误，参考测试用例03，再一次说明没有严格证明的贪心都是扯淡的
        /// </summary>
        /// <param name="items"></param>
        /// <param name="budget"></param>
        /// <returns></returns>
        public int MaximumSaleItems(int[][] items, int budget)
        {
            int min_price = items[0][1], len = items.Length;
            Array.Sort(items, (x, y) => x[0] - y[0]);
            PriorityQueue<(int, int), double> minpq = new PriorityQueue<(int, int), double>();  // (价格, 数量)
            for (int i = 0, cnt; i < len; i++)
            {
                min_price = Math.Min(min_price, items[i][1]);
                minpq.Enqueue((items[i][1], 1), items[i][1]);
                cnt = 1;
                for (int j = i - 1; j >= 0; j--) if (items[j][0] == items[i][0]) cnt++;
                for (int j = i + 1; j < len; j++) if (items[j][0] % items[i][0] == 0) cnt++;
                minpq.Enqueue((items[i][1], cnt), 1D * items[i][1] / cnt);
            }

            int result = 0, price, count;
            while (minpq.Count > 0 && budget >= min_price)
            {
                (price, count) = minpq.Dequeue();
                switch ((budget - price, count))
                {
                    case ( >= 0, 1): result += budget / price; goto ENDLOOP;
                    case ( >= 0, _): result += count; budget -= price; break;
                    case ( < 0, 1): goto ENDLOOP;
                    case ( < 0, _): break;
                }
            }
        ENDLOOP:;

            return result;
        }
    }
}
