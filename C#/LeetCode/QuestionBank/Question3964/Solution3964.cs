using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3964
{
    public class Solution3964 : Interface3964
    {
        /// <summary>
        /// 合并区间
        /// </summary>
        /// <param name="lights"></param>
        /// <returns></returns>
        public int MinLights(int[] lights)
        {
            int result = 0, len = lights.Length;
            List<(int, int)> _ranges = [];
            for (int i = 0; i < len; i++) if (lights[i] > 0) _ranges.Add((Math.Max(0, i - lights[i]), Math.Min(len - 1, i + lights[i])));
            _ranges.Sort((x, y) => x.Item1 != y.Item1 ? x.Item1 - y.Item1 : x.Item2 - y.Item2);
            if (_ranges.Count == 0) return (len + 2) / 3;

            List<(int, int)> ranges = [(-1, -1)];
            int l = _ranges[0].Item1, r = _ranges[0].Item1, cnt = _ranges.Count;
            for (int i = 0; i < cnt; i++)
            {
                if (r + 1 >= _ranges[i].Item1) r = Math.Max(r, _ranges[i].Item2); else { ranges.Add((l, r)); (l, r) = _ranges[i]; }
            }
            ranges.Add((l, r));
            ranges.Add((len, len));

            cnt = ranges.Count;
            for (int i = 1; i < cnt; i++) result += (ranges[i].Item1 - ranges[i - 1].Item2 - 1 + 2) / 3;

            return result;
        }
    }
}
