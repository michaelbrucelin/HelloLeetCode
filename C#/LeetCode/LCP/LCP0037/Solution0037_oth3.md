### [斜率排序](https://leetcode.cn/problems/zui-xiao-ju-xing-mian-ji/solutions/1276312/xie-lu-pai-xu-by-liu-ke-6o-ah51/?envType=problem-list-v2&envId=04xjKEs9)

#### 解题思路

斜率排序
![](./assets/img/Solution0037_oth3.webp)

#### 代码

```csharp
public class Solution {
    public double MinRecSize(int[][] lines) {
            int length = lines.Length;
            Dictionary<int, int[]> dict = new Dictionary<int, int[]>();
            double xMax = double.MinValue, xMin = double.MaxValue, yMax = double.MinValue, yMin = double.MaxValue, max = 0;
            double tmp1 = 0,tmp2=0;
            for (int i = 0; i < length; i++)
            {
                if (dict.ContainsKey(lines[i][0]))
                {
                    var tmpList = dict[lines[i][0]];

                    if (tmpList[0] > lines[i][1])
                        dict[lines[i][0]][0] = lines[i][1];
                    if (tmpList[1] < lines[i][1])
                        dict[lines[i][0]][1] = lines[i][1];
                }
                else
                {
                    dict.Add(lines[i][0], new int[] { lines[i][1], lines[i][1] });
                }
            }

            int[] keys = dict.Keys.ToArray();
            MergeSort(keys);

            for (int i = 1; i < dict.Count; i++)
            {
                int j = i - 1;
                tmp1 = (dict[keys[i]][1] - dict[keys[j]][0]) * 1.0 / (keys[j] - keys[i]);
                tmp2 = (dict[keys[i]][0] - dict[keys[j]][1]) * 1.0 / (keys[j] - keys[i]);

                xMin = Math.Min(xMin, tmp1);
                xMax = Math.Max(xMax, tmp2);

                tmp1 = tmp1 * keys[i] + dict[keys[i]][1];
                tmp2 = tmp2 * keys[i] + dict[keys[i]][0];

                yMin = Math.Min(yMin, tmp1);
                yMax = Math.Max(yMax, tmp2);
            }
            if (xMax != double.MinValue && xMin != double.MaxValue && yMax != double.MinValue && yMin != double.MaxValue)
                max = (xMax - xMin) * (yMax - yMin);
            return max;
    }

     private static void MergeSort(int[] nums)
        {
            int length = 1;
            int[] tmp = new int[nums.Length];
            while (length < nums.Length)
            {
                Merge_Sort(nums, tmp, length);
                length = 2 * length;
                Merge_Sort(tmp, nums, length);
                length = 2 * length;
            }
        }

        private static void Merge_Sort(int[] nums, int[] tmp, int length)
        {
            int i = 0;
            for (; i + 2 * length <= nums.Length; i += 2 * length)
            {
                Merge(nums, tmp, i, i + length, i + 2 * length - 1);
            }
            if (i + length < nums.Length)
                Merge(nums, tmp, i, i + length, nums.Length - 1);
            else
                for (int j = i; j < nums.Length; j++)
                    tmp[j] = nums[j];

        }
        private static void Merge(int[] nums, int[] tmp, int l, int r, int rEnd)
        {
            int tmpIndex = l, lEnd = r - 1;
            while (l <= lEnd && r <= rEnd)
            {
                if (nums[l] <= nums[r])
                    tmp[tmpIndex++] = nums[l++];
                else
                    tmp[tmpIndex++] = nums[r++];
            }
            while (l <= lEnd)
                tmp[tmpIndex++] = nums[l++];
            while (r <= rEnd)
                tmp[tmpIndex++] = nums[r++];
        }
}
```
