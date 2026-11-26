using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2607
{
    public class Solution2607 : Interface2607
    {
        /// <summary>
        /// 中位数定理
        /// 最终调整为arr[0]   == arr[k]    == arr[2k]   == ...
        ///           arr[1]   == arr[k+1]  == arr[2k+1] == ...
        ///           ... ...
        ///           arr[k-1] == arr[2k-1] == arr[3k-1] == ...
        /// 注意，有可能即使 k = 10，也有可能 arr[0] == arr[1]，因为是循环数组
        /// 按照上面加数组分成几组最终相等的值之后，每一组调整为这一组的中位数就是最优解
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public long MakeSubKSumEqual(int[] arr, int k)
        {
            int len = arr.Length;
            bool[] mask = new bool[len];
            List<List<int>> groups = [];
            for (int i = 0, j; i < len; i++) if (!mask[i])
                {
                    j = i;
                    List<int> group = [];
                    while (!mask[j]) { group.Add(arr[j]); mask[j] = true; j = (j + k) % len; }
                    group.Sort();
                    groups.Add(group);
                }

            long result = 0;
            for (int i = 0, x, y, _cnt, cnt = groups.Count; i < cnt; i++)
            {
                x = groups[i][y = groups[i].Count >> 1];
                _cnt = groups[i].Count;
                for (int j = 0; j < y; j++) result += x - groups[i][j];
                for (int j = y + 1; j < _cnt; j++) result += groups[i][j] - x;
            }

            return result;
        }
    }
}
