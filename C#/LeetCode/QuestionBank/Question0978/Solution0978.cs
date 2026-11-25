using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0978
{
    public class Solution0978 : Interface0978
    {
        /// <summary>
        /// 遍历
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        public int MaxTurbulenceSize(int[] arr)
        {
            if (arr.Length < 2) return arr.Length;

            int result = 1, sign = 0, _sign, span = 1, len = arr.Length;
            for (int i = 1; i < len; i++)
            {
                _sign = Math.Sign(arr[i] - arr[i - 1]);
                if (_sign != 0 && (sign == 0 || _sign != sign))
                {
                    sign = _sign;
                    span++;
                }
                else
                {
                    result = Math.Max(result, span);
                    sign = _sign;
                    span = Math.Abs(_sign) + 1;
                }
            }
            result = Math.Max(result, span);

            return result;
        }
    }
}
