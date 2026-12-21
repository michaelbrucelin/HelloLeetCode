using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1348
{
    /// <summary>
    /// Your TweetCounts object will be instantiated and called as such:
    /// TweetCounts obj = new TweetCounts();
    /// obj.RecordTweet(tweetName,time);
    /// IList<int> param_2 = obj.GetTweetCountsPerFrequency(freq,tweetName,startTime,endTime);
    /// </summary>
    public interface Interface1348
    {
        // public TweetCounts(){ }

        public void RecordTweet(string tweetName, int time);

        public IList<int> GetTweetCountsPerFrequency(string freq, string tweetName, int startTime, int endTime);
    }
}
