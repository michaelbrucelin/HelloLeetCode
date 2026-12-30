using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2053
{
    public class Solution2053_api : Interface2053
    {
        public string KthDistinct(string[] arr, int k)
        {
            return arr.Select((str, id) => (str, id))
                      .GroupBy(item => item.str)
                      .Select(g => new { Str = g.Key, Cnt = g.Count(), Id = g.Min(gg => gg.id) })
                      .Where(item => item.Cnt == 1)
                      .OrderBy(item => item.Id)
                      .Skip(k - 1)
                      .DefaultIfEmpty(new { Str = "", Cnt = -1, Id = -1 })
                      .First().Str;
        }
    }
}
