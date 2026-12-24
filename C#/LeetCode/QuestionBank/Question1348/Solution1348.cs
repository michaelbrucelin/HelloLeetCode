using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1348
{
    public class Solution1348
    {
    }

    /// <summary>
    /// 模拟
    /// </summary>
    public class TweetCounts
    {
        public TweetCounts()
        {
            map = new Dictionary<string, List<int>>();
        }

        private Dictionary<string, List<int>> map;

        public void RecordTweet(string tweetName, int time)
        {
            if (map.TryGetValue(tweetName, out var list)) list.Add(time); else map.Add(tweetName, [time]);
        }

        public IList<int> GetTweetCountsPerFrequency(string freq, string tweetName, int startTime, int endTime)
        {
            int span = freq switch { "minute" => 60, "hour" => 3600, "day" => 86400, _ => -1 };
            int[] result = new int[(endTime - startTime) / span + 1];
            List<int> list;
            if (!map.TryGetValue(tweetName, out list)) return result;
            // 下面可以考虑先排序再二分，看题目的数据量，没有必要，这里直接遍历
            // list.Sort();
            for (int i = 0, time, cnt = list.Count; i < cnt; i++) if ((time = list[i]) >= startTime && time <= endTime)
                {
                    result[(time - startTime) / span]++;
                }

            return result;
        }
    }
}
