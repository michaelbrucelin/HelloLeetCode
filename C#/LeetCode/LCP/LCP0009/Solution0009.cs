using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0009
{
    public class Solution0009 : Interface0009
    {
        /// <summary>
        /// 贪心，倒序BFS
        /// 核心思路
        /// 1. 找出1步出界的位置，遍历即可，索引集合为 s1，其中最左侧的位置为 id1
        /// 2. 找出2步出界的位置，id1右侧的所有位置 + 向右1步在 s1 中，索引集合为 s2，最左侧为 id2
        /// 3. 找出3步出界的位置，... ...
        /// 
        /// 逻辑没问题，TLE，参考测试用例02
        /// </summary>
        /// <param name="jump"></param>
        /// <returns></returns>
        public int MinJump(int[] jump)
        {
            if (jump[0] >= jump.Length) return 1;

            int left = jump.Length, _left, len = jump.Length;
            Dictionary<int, List<int>> map = new Dictionary<int, List<int>>();
            HashSet<int> all = [], set = [], _set = [];
            for (int i = 0, j; i < len; i++)
            {
                j = i + jump[i];
                if (j < len) all.Add(i); else { set.Add(i); left = Math.Min(left, i); }         // left其实不用比较，这里从左向右遍历，第一个就是最小的
                if (map.TryGetValue(j, out List<int> _ids)) _ids.Add(i); else map.Add(j, [i]);
            }
            if (set.Contains(jump[0])) return 2;

            int result = 2;
            while (true)
            {
                result++;
                _left = len; _set.Clear();
                foreach (int x in all) if (x > left) { all.Remove(x); _set.Add(x); _left = Math.Min(_left, x); }
                foreach (int y in set) if (map.TryGetValue(y, out List<int> _ids)) foreach (int x in _ids) { all.Remove(x); _set.Add(x); _left = Math.Min(_left, x); }
                if (_set.Contains(jump[0])) break;
                set.Clear(); set.UnionWith(_set);
                left = _left;
            }

            return result;
        }
    }
}
