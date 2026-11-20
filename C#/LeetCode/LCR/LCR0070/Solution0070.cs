using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0070
{
    public class Solution0070 : Interface0070
    {
        /// <summary>
        /// 二分
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int SingleNonDuplicate(int[] nums)
        {
            if (nums.Length == 1) return nums[0];
            if (nums[0] != nums[1]) return nums[0];     // 哨兵
            if (nums[^1] != nums[^2]) return nums[^1];  // 哨兵

            int lo = 0, hi = nums.Length - 1, mid;
            while (lo <= hi)
            {
                mid = lo + ((hi - lo) >> 1);
                if (nums[mid] != nums[mid - 1] && nums[mid] != nums[mid + 1]) return nums[mid];
                if (nums[mid] != nums[mid - 1])
                {
                    if ((mid & 1) != 0) hi = mid - 1; else lo = mid + 1;
                }
                else
                {
                    if ((mid & 1) != 0) lo = mid + 1; else hi = mid - 1;
                }
            }

            throw new Exception("logic error.");
        }
    }
}
