### [最小平均差](https://leetcode.cn/problems/minimum-average-difference/solutions/4061408/zui-xiao-ping-jun-chai-by-leetcode-solut-iekr/)

#### 方法一：前缀和

**思路与算法**

令数组 $nums$ 的长度为 $n$。我们可以枚举每个下标，计算对应的平均差，并维护最优答案。关键在于如何快速求出左右两部分的元素和。

首先遍历数组，计算所有元素的总和 $total$。随后从左到右枚举下标 $i$，用变量 $prefix$ 维护前缀和，初始值为 $0$。每次先将 $nums[i]$ 加入 $prefix$，此时前 $i+1$ 个元素的和为 $prefix$，后 $n-i-1$ 个元素的和为 $total-prefix$。

因此，左右两部分的平均值可以分别计算如下：

- 前 $i+1$ 个元素的平均值为 $left=\Big\lfloor\dfrac{prefix}{i+1}\Big\rfloor$。
- 当 $i<n-1$ 时，后 $n-i-1$ 个元素的平均值为 $right=\Big\lfloor\dfrac{total-prefix}{n-i-1}\Big\rfloor$；当 $i=n-1$ 时，右侧没有元素，根据题意令 $right=0$。

两个平均值分别向下取整后，下标 $i$ 对应的平均差为 $diff=\vert left-right\vert $。由于数组元素非负，支持整数除法的语言可以直接使用整除计算平均值。

在遍历过程中，用 $minDiff$ 记录最小平均差，用 $ans$ 记录对应下标。只有当 $diff<minDiff$ 时，才更新这两个变量。由于下标按升序枚举，平均差相等时保留原答案，就能保证最终返回最小的下标。

实现时，只需要维护当前前缀和，不需要额外创建前缀和数组。需要注意，元素和最大可以达到 $10^{10}$，C++、Java 等语言应使用 $64$ 位整数保存元素和。

**代码**

```C++
class Solution {
public:
    int minimumAverageDifference(vector<int>& nums) {
        int n = nums.size(), ans = 0;
        long long total = accumulate(nums.begin(), nums.end(), 0LL);
        long long prefix = 0, minDiff = LLONG_MAX;
        for (int i = 0; i < n; i++) {
            prefix += nums[i];
            long long left = prefix / (i + 1);
            long long right = i + 1 < n ? (total - prefix) / (n - i - 1) : 0;
            long long diff = abs(left - right);
            if (diff < minDiff) {
                minDiff = diff;
                ans = i;
            }
        }
        return ans;
    }
};
```

```Java
class Solution {
    public int minimumAverageDifference(int[] nums) {
        int n = nums.length, ans = 0;
        long total = 0;
        for (int x : nums) {
            total += x;
        }
        long prefix = 0, minDiff = Long.MAX_VALUE;
        for (int i = 0; i < n; i++) {
            prefix += nums[i];
            long left = prefix / (i + 1);
            long right = i + 1 < n ? (total - prefix) / (n - i - 1) : 0;
            long diff = Math.abs(left - right);
            if (diff < minDiff) {
                minDiff = diff;
                ans = i;
            }
        }
        return ans;
    }
}
```

```Python
class Solution:
    def minimumAverageDifference(self, nums: List[int]) -> int:
        n = len(nums)
        total = sum(nums)
        prefix = 0
        min_diff = float("inf")
        ans = 0
        for i, x in enumerate(nums):
            prefix += x
            left = prefix // (i + 1)
            right = (total - prefix) // (n - i - 1) if i + 1 < n else 0
            diff = abs(left - right)
            if diff < min_diff:
                min_diff = diff
                ans = i
        return ans
```

```Go
func minimumAverageDifference(nums []int) int {
    n, ans := len(nums), 0
    var total, prefix int64
    for _, x := range nums {
        total += int64(x)
    }
    minDiff := int64(1<<63 - 1)
    for i, x := range nums {
        prefix += int64(x)
        left := prefix / int64(i+1)
        var right int64
        if i+1 < n {
            right = (total - prefix) / int64(n-i-1)
        }
        diff := left - right
        if diff < 0 {
            diff = -diff
        }
        if diff < minDiff {
            minDiff = diff
            ans = i
        }
    }
    return ans
}
```

```CSharp
public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length, ans = 0;
        long total = 0;
        foreach (int x in nums) {
            total += x;
        }
        long prefix = 0, minDiff = long.MaxValue;
        for (int i = 0; i < n; i++) {
            prefix += nums[i];
            long left = prefix / (i + 1);
            long right = i + 1 < n ? (total - prefix) / (n - i - 1) : 0;
            long diff = Math.Abs(left - right);
            if (diff < minDiff) {
                minDiff = diff;
                ans = i;
            }
        }
        return ans;
    }
}
```

```C
int minimumAverageDifference(int* nums, int numsSize) {
    int ans = 0;
    long long total = 0;
    for (int i = 0; i < numsSize; i++) {
        total += nums[i];
    }
    long long prefix = 0, minDiff = LLONG_MAX;
    for (int i = 0; i < numsSize; i++) {
        prefix += nums[i];
        long long left = prefix / (i + 1);
        long long right = i + 1 < numsSize ? (total - prefix) / (numsSize - i - 1) : 0;
        long long diff = llabs(left - right);
        if (diff < minDiff) {
            minDiff = diff;
            ans = i;
        }
    }
    return ans;
}
```

```JavaScript
var minimumAverageDifference = function(nums) {
    const n = nums.length;
    const total = nums.reduce((sum, x) => sum + x, 0);
    let prefix = 0, minDiff = Infinity, ans = 0;
    for (let i = 0; i < n; i++) {
        prefix += nums[i];
        const left = Math.floor(prefix / (i + 1));
        const right = i + 1 < n ? Math.floor((total - prefix) / (n - i - 1)) : 0;
        const diff = Math.abs(left - right);
        if (diff < minDiff) {
            minDiff = diff;
            ans = i;
        }
    }
    return ans;
};
```

```TypeScript
function minimumAverageDifference(nums: number[]): number {
    const n = nums.length;
    const total = nums.reduce((sum, x) => sum + x, 0);
    let prefix = 0, minDiff = Infinity, ans = 0;
    for (let i = 0; i < n; i++) {
        prefix += nums[i];
        const left = Math.floor(prefix / (i + 1));
        const right = i + 1 < n ? Math.floor((total - prefix) / (n - i - 1)) : 0;
        const diff = Math.abs(left - right);
        if (diff < minDiff) {
            minDiff = diff;
            ans = i;
        }
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn minimum_average_difference(nums: Vec<i32>) -> i32 {
        let n = nums.len();
        let total: i64 = nums.iter().map(|&x| x as i64).sum();
        let mut prefix = 0i64;
        let mut min_diff = i64::MAX;
        let mut ans = 0;
        for (i, &x) in nums.iter().enumerate() {
            prefix += x as i64;
            let left = prefix / (i + 1) as i64;
            let right = if i + 1 < n {
                (total - prefix) / (n - i - 1) as i64
            } else {
                0
            };
            let diff = (left - right).abs();
            if diff < min_diff {
                min_diff = diff;
                ans = i;
            }
        }
        ans as i32
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是数组 $nums$ 的长度。计算总和需要遍历一次数组，随后枚举所有下标，每个下标的平均差都可以在 $O(1)$ 时间内计算。
- 空间复杂度：$O(1)$。只使用了若干额外变量。
