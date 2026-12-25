using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3964
{
    public class Solution3964_2 : Interface3964
    {
        /// <summary>
        /// 差分数组
        /// 统计每个位置被多少个灯泡照亮
        /// </summary>
        /// <param name="lights"></param>
        /// <returns></returns>
        public int MinLights(int[] lights)
        {
            int len = lights.Length;
            int[] diff = new int[len + 1];
            for (int i = 0; i < len; i++) if (lights[i] > 0)
                {
                    diff[Math.Max(0, i - lights[i])]++;
                    diff[Math.Min(len - 1, i + lights[i]) + 1]--;
                }
            for (int i = 1; i < len; i++) diff[i] += diff[i - 1];

            int result = 0, cnt = 0;
            for (int i = 0; i < len; i++)
            {
                if (diff[i] == 0) cnt++; else { result += (cnt + 2) / 3; cnt = 0; }
            }
            result += (cnt + 2) / 3;

            return result;
        }
    }
}
