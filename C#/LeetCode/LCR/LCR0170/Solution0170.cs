using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0170
{
    public class Solution0170 : Interface0170
    {
        /// <summary>
        /// 归并排序
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public int ReversePairs(int[] record)
        {
            int result = 0;
            int[] buffer = new int[record.Length];
            merge_sort(record, 0, record.Length - 1, buffer, ref result);
            return result;

            static void merge_sort(int[] array, int left, int right, int[] buffer, ref int count)
            {
                if (left >= right) return;
                int mid = left + ((right - left) >> 1);
                merge_sort(array, left, mid, buffer, ref count);
                merge_sort(array, mid + 1, right, buffer, ref count);

                int pl = left, pr = mid + 1, p = left;
                while (pl <= mid && pr <= right)
                {
                    if (array[pl] <= array[pr]) { buffer[p++] = array[pl++]; } else { count += mid - pl + 1; buffer[p++] = array[pr++]; }
                }
                while (pl <= mid) buffer[p++] = array[pl++];
                while (pr <= right) buffer[p++] = array[pr++];
                for (int i = left; i <= right; i++) array[i] = buffer[i];
            }
        }
    }
}
