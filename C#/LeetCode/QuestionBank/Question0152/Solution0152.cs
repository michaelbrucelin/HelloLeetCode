using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0152
{
    public class Solution0152 : Interface0152
    {
        /// <summary>
        /// 枚举右，维护左
        /// 假定遍历到nums[i]，此时nums[0]*..*nums[i] = prod
        /// 如果左侧全部prod都是0，仅可能是nums[i]
        /// 如果prod=0，仅可能为0
        /// 如果prod>0，prod/左侧最小正乘积，没有正乘积，prod/左侧最小负乘积
        /// 如果prod<0，prod/左侧最大负乘积，没有负乘积，prod/左侧最大正乘积
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int MaxProduct(int[] nums)
        {
            int result = nums[0], len = nums.Length;
            long lmax1 = 1, lmax2 = int.MinValue, prod = 1;
            for (int i = 0, num; i < len; i++)
            {
                result = Math.Max(result, num = nums[i]);
                if (num == 0) { lmax1 = 1; lmax2 = int.MinValue; prod = 1; continue; }
                prod *= num;
                if (prod > 0)
                {
                    result = Math.Max(result, (int)prod);
                    lmax1 = Math.Max(lmax1, prod);
                }
                else  // if (prod < 0)
                {
                    if (lmax2 != int.MinValue) result = Math.Max(result, (int)(prod / lmax2));
                    else if (lmax1 != 0) result = Math.Max(result, (int)(prod / lmax1));
                    lmax2 = Math.Max(lmax2, prod);
                }
            }

            return result;
        }
    }
}
