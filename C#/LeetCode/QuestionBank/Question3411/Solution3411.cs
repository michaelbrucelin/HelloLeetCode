using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question3411
{
    public class Solution3411 : Interface3411
    {
        /// <summary>
        /// 暴力枚举
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int MaxLength(int[] nums)
        {
            int result = 1, len = nums.Length;
            for (int i = 0; i < len; i++) for (int j = i + 1; j < len; j++)
                {
                    if (Check(nums, i, j)) result = Math.Max(result, j - i + 1);
                }

            return result;

            static bool Check(int[] nums, int l, int r)
            {
                BigInteger prod = 1, gcd = nums[l], lcm = 1;
                for (int i = l; i <= r; i++)
                {
                    prod *= nums[i];
                    gcd = GetGCD((int)gcd, nums[i]);
                    lcm = lcm * nums[i] / GetGCD((int)lcm, nums[i]);
                }

                return prod == gcd * lcm;
            }

            static int GetGCD(int x, int y)
            {
                if (x == y) return x;

                int move = 0;
                while (x != y) switch ((x & 1, y & 1))
                    {
                        case (0, 0): x >>= 1; y >>= 1; move++; break;
                        case (0, 1): x >>= 1; break;
                        case (1, 0): y >>= 1; break;
                        default:  // (1, 1)
                            if (x > y) x = (x - y) >> 1; else y = (y - x) >> 1;
                            break;
                    }

                return x << move;
            }
        }
    }
}
