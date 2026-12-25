using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0672
{
    public class Solution0672_3 : Interface0672
    {
        /// <summary>
        /// 枚举
        /// 1. 每个开关只有 “不按” 和 “按1次” 两种状态
        ///     presses = 0, (0)                  只有这1种可能，全都不按
        ///     presses = 1, (1)                  只有这1种可能，选1个开关按下即可
        ///     presses = 2, (0) (1,1)            只有这2种可能，全都不按 或 选2个开关按下即可
        ///     presses = 3, (1) (1,1,1)          只有这2种可能，选1个开关按下 或 选3个开关按下即可
        ///     presses = 4, (0) (1,1) (1,1,1,1)  只有这3种可能，全都不按 或 选2个开关按下 或 按下全部开关即可
        ///     presses = 5, (1) (1,1,1)          与 presses = 3 一致，发生循环
        ///     presses > 4, 3 4 3 4 循环
        /// 2. 如果超过 6 盏灯，只考虑前 6 盏灯即可，因为 x+6 这盏灯与 x 这盏灯状态一定一致
        /// 基于上面两点，所以可以直接枚举全部状态
        /// </summary>
        /// <param name="n"></param>
        /// <param name="presses"></param>
        /// <returns></returns>
        public int FlipLights(int n, int presses)
        {
            if (presses == 0) return 1;
            if (n > 6) n = 6;
            if (presses > 4) presses = 4 - (presses & 1);

            HashSet<int> set = [];
            enumerate(n, presses, set);
            return set.Count;

            static void enumerate(int n, int presses, HashSet<int> set)
            {
                int init;
                switch (presses)                                                                                                                // 1 全部, 2 偶数, 3 奇数, 4 3k+1
                {
                    case 1:
                        init = 0; for (int i = 0; i < n; i++) init ^= 1 << i; set.Add(init);                                                    // (1) 选择按1号开关
                        init = 0; for (int i = 0; i < n; i += 2) init ^= 1 << i; set.Add(init);                                                 // (2) 选择按2号开关
                        init = 0; for (int i = 1; i < n; i += 2) init ^= 1 << i; set.Add(init);                                                 // (3) 选择按3号开关
                        init = 0; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);                                                 // (4) 选择按4号开关
                        break;
                    case 2:
                        set.Add(0);                                                                                                             // (0)   选择不按开关
                        init = 0; for (int i = 1; i < n; i += 2) init ^= 1 << i; set.Add(init);                                                 // (1,2) 选择1,2号开关，等价于选择3号开关
                        init = 0; for (int i = 0; i < n; i += 2) init ^= 1 << i; set.Add(init);                                                 // (1,3) 选择1,3号开关，等价于选择2号开关
                        init = 0; for (int i = 0; i < n; i++) init ^= 1 << i; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);     // (1,4)
                        init = 0; for (int i = 0; i < n; i++) init ^= 1 << i; set.Add(init);                                                    // (2,3) 选择2,3号开关，等价于选择1号开关
                        init = 0; for (int i = 0; i < n; i += 2) init ^= 1 << i; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);  // (2,4)
                        init = 0; for (int i = 1; i < n; i += 2) init ^= 1 << i; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);  // (3,4)
                        break;
                    case 3:
                        enumerate(n, 1, set);
                        set.Add(0);                                                                                                             // (1,2,3) 选择按1,2,3号开关，等价于没按开关
                        init = 0; for (int i = 1; i < n; i += 2) init ^= 1 << i; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);  // (1,2,4) 选择按1,2,4号开关，等价于选择3,4号开关
                        init = 0; for (int i = 0; i < n; i += 2) init ^= 1 << i; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);  // (1,3,4) 选择按1,3,4号开关，等价于选择2,4号开关
                        init = 0; for (int i = 0; i < n; i++) init ^= 1 << i; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);     // (2,3,4) 选择按2,3,4号开关，等价于选择1,4号开关
                        break;
                    case 4:
                        enumerate(n, 2, set);
                        init = 0; for (int i = 0; i < n; i += 3) init ^= 1 << i; set.Add(init);                                                 // (1,2,3,4) 选择按1,2,3,4号开关，等价于选择4号开关
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
