using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1003
{
    public class Solution1003 : Interface1003
    {
        /// <summary>
        /// 二分
        /// 先二分查找旋转的位置，再二分查找值
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public int Search(int[] arr, int target)
        {
            if (arr[0] < arr[^1]) return Search(arr, 0, arr.Length - 1, target);

            int pivot = 0, lo = 0, hi = arr.Length - 1, mid;
            while (lo < hi)
            {
                mid = lo + ((hi - lo) >> 1);
                if (arr[mid] >= arr[0])
                {
                    pivot = mid; lo = mid + 1;
                }
                else
                {
                    hi = mid - 1;
                }
            }

            return target >= arr[0] ? Search(arr, 0, pivot, target) : Search(arr, pivot + 1, arr.Length - 1, target);

            static int Search(int[] arr, int lo, int hi, int target)
            {
                int result = -1, mid;
                while (lo <= hi)
                {
                    mid = lo + ((hi - lo) >> 1);
                    if (arr[mid] >= target)
                    {
                        if (arr[mid] == target) result = mid;
                        hi = mid - 1;
                    }
                    else
                    {
                        lo = mid + 1;
                    }
                }
                return result;
            }
        }
    }
}
