### [替换至多一个元素后最长非递减子数组](https://leetcode.cn/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/solutions/4065806/ti-huan-zhi-duo-yi-ge-yuan-su-hou-zui-ch-mg8u/)

#### 方法一：枚举非递减段

**思路与算法**

将数组划分为若干个极长非递减段，即无法再向左右扩展的非递减子数组。相邻两段的交界处一定满足前一个元素大于后一个元素。

替换一个元素只能改变它与左右相邻元素的大小关系。对于连续的三个极长非递减段，如果中间的段长度大于 $1$，那么总有一侧没有被替换，从而无法满足非递减关系。如果中间的长度等于 $1$，记该元素为 $b$，相邻的元素为 $a,c$ 满足 $a>b>c$。替换 $b$ 为 $b^′$ 后，需要满足 $a\le b^′\le c$，与 $a>c$ 矛盾。因此替换后的非递减子数组，至多跨越原数组中的两段。

对于每一段，如果它没有覆盖整个数组，就可以将某一侧的相邻元素替换为该段的端点值，使长度增加 $1$。因此，可以用这一段的长度加 $1$ 更新答案，但结果不能超过数组长度。

考虑连接相邻两段，设右段的起始下标为 $l$。由于左段的最后一个元素大于右段的第一个元素，必须替换这两个边界元素中的一个：

- 替换左段的最后一个元素。当左段只有一个元素，或者 $nums[l-2]\le nums[l]$ 时，可以将左段的最后一个元素替换为右段的第一个元素，连接完整的两段。
- 替换右段的第一个元素。当右段只有一个元素，或者 $nums[l-1]\le nums[l+1]$ 时，可以将右段的第一个元素替换为左段的最后一个元素，连接完整的两段。

只要其中一个条件成立，就可以用两段的长度之和更新答案。如果对应条件不成立，那么替换该边界元素时，它所在段的其他元素都无法保留，长度不超过另一段的长度加 $1$，已经在前一种情况中考虑。

从左向右枚举各段时，上一段已经确定，因此只需要保留它的长度，无需存储所有段的信息。

**代码**

```C++
class Solution {
public:
    int longestSubarray(vector<int>& nums) {
        int n = nums.size();
        int ans = 1, pre = 0;
        int l = 0;
        while (l < n) {
            int r = l;
            while (r + 1 < n && nums[r] <= nums[r + 1]) {
                ++r;
            }
            int len = r - l + 1;
            ans = max(ans, min(n, len + 1));
            if (l > 0 && (pre == 1 || len == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1])) {
                ans = max(ans, pre + len);
            }
            pre = len;
            l = r + 1;
        }
        return ans;
    }
};
```

```Python
class Solution:
    def longestSubarray(self, nums: List[int]) -> int:
        n = len(nums)
        ans, pre = 1, 0
        l = 0
        while l < n:
            r = l
            while r + 1 < n and nums[r] <= nums[r + 1]:
                r += 1
            length = r - l + 1
            ans = max(ans, min(n, length + 1))
            if l > 0 and (pre == 1 or length == 1 or nums[l - 2] <= nums[l] or nums[l - 1] <= nums[l + 1]):
                ans = max(ans, pre + length)
            pre = length
            l = r + 1
        return ans
```

```Java
class Solution {
    public int longestSubarray(int[] nums) {
        int n = nums.length;
        int ans = 1, pre = 0;
        int l = 0;
        while (l < n) {
            int r = l;
            while (r + 1 < n && nums[r] <= nums[r + 1]) {
                r++;
            }
            int length = r - l + 1;
            ans = Math.max(ans, Math.min(n, length + 1));
            if (l > 0 && (pre == 1 || length == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1])) {
                ans = Math.max(ans, pre + length);
            }
            pre = length;
            l = r + 1;
        }
        return ans;
    }
}
```

```CSharp
public class Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length;
        int ans = 1, pre = 0;
        int l = 0;
        while (l < n) {
            int r = l;
            while (r + 1 < n && nums[r] <= nums[r + 1]) {
                r++;
            }
            int length = r - l + 1;
            ans = Math.Max(ans, Math.Min(n, length + 1));
            if (l > 0 && (pre == 1 || length == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1])) {
                ans = Math.Max(ans, pre + length);
            }
            pre = length;
            l = r + 1;
        }
        return ans;
    }
}
```

```Go
func longestSubarray(nums []int) int {
    n := len(nums)
    ans, pre := 1, 0
    l := 0
    for l < n {
        r := l
        for r+1 < n && nums[r] <= nums[r+1] {
            r++
        }
        length := r - l + 1
        if m := length + 1; m < n {
            if m > ans {
                ans = m
            }
        } else {
            if n > ans {
                ans = n
            }
        }
        if l > 0 && (pre == 1 || length == 1 || nums[l-2] <= nums[l] || nums[l-1] <= nums[l+1]) {
            if pre+length > ans {
                ans = pre + length
            }
        }
        pre = length
        l = r + 1
    }
    return ans
}
```

```C
int longestSubarray(int* nums, int numsSize) {
    int n = numsSize;
    int ans = 1, pre = 0;
    int l = 0;
    while (l < n) {
        int r = l;
        while (r + 1 < n && nums[r] <= nums[r + 1]) {
            r++;
        }
        int length = r - l + 1;
        ans = fmax(ans, fmin(n, length + 1));
        if (l > 0 && (pre == 1 || length == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1])) {
            ans = fmax(ans, pre + length);
        }
        pre = length;
        l = r + 1;
    }
    return ans;
}
```

```JavaScript
var longestSubarray = function(nums) {
    const n = nums.length;
    let ans = 1, pre = 0;
    let l = 0;
    while (l < n) {
        let r = l;
        while (r + 1 < n && nums[r] <= nums[r + 1]) {
            r++;
        }
        const length = r - l + 1;
        ans = Math.max(ans, Math.min(n, length + 1));
        if (l > 0 && (pre === 1 || length === 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1])) {
            ans = Math.max(ans, pre + length);
        }
        pre = length;
        l = r + 1;
    }
    return ans;
};
```

```TypeScript
function longestSubarray(nums: number[]): number {
    const n = nums.length;
    let ans = 1, pre = 0;
    let l = 0;
    while (l < n) {
        let r = l;
        while (r + 1 < n && nums[r] <= nums[r + 1]) {
            r++;
        }
        const length = r - l + 1;
        ans = Math.max(ans, Math.min(n, length + 1));
        if (l > 0 && (pre === 1 || length === 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1])) {
            ans = Math.max(ans, pre + length);
        }
        pre = length;
        l = r + 1;
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn longest_subarray(nums: Vec<i32>) -> i32 {
        let n = nums.len();
        let mut ans: i32 = 1;
        let mut pre: i32 = 0;
        let mut l: usize = 0;
        while l < n {
            let mut r = l;
            while r + 1 < n && nums[r] <= nums[r + 1] {
                r += 1;
            }
            let length = (r - l + 1) as i32;
            ans = ans.max((n as i32).min(length + 1));
            if l > 0
                && (pre == 1
                    || length == 1
                    || nums[l - 2] <= nums[l]
                    || nums[l - 1] <= nums[l + 1])
            {
                ans = ans.max(pre + length);
            }
            pre = length;
            l = r + 1;
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是数组 $nums$ 的长度。各段互不重叠，扫描各段的总时间为 $O(n)$，每对相邻段只需要 $O(1)$ 的时间判断能否连接。
- 空间复杂度：$O(1)$。只需要使用常数个额外变量。
