### [修改数组后最大化数组中的连续元素数目](https://leetcode.cn/problems/maximize-consecutive-elements-in-an-array-after-modification/solutions/4055275/xiu-gai-shu-zu-hou-zui-da-hua-shu-zu-zho-ygwz/)

#### 方法一：排序 + 动态规划

**思路与算法**

题目要求我们在将每个元素增加至多 $1$ 后，选出尽可能多的元素，使它们按升序排列后，相邻元素之差都为 $1$。

首先将数组 $nums$ 按升序排序。对于两个原本不同的整数 $a<b$，有 $a+1\le b$，因此修改后它们的大小关系不会颠倒。对于相同的元素，可以将保持不变的元素放在增加 $1$ 的元素之前。因此，我们可以按照排序后的顺序，考虑如何将当前元素接到已有连续序列的末尾。

这个问题可以使用动态规划解决。令 $dp[v]$ 表示从已经遍历的元素中选取若干个元素，并进行合法修改后，以 $v$ 为末尾的连续序列的最大长度。使用哈希表保存这些状态，不存在的状态视为 $0$。

对于当前遍历到的元素 $x$，有以下两种选取方式：

1. 将 $x$ 增加 $1$。此时可以将它接到以 $x$ 为末尾的连续序列后面，得到长度为 $dp[x]+1$ 的连续序列，因此更新 $dp[x+1]=max(dp[x+1],dp[x]+1)$。
2. 保持 $x$ 不变。此时可以将它接到以 $x-1$ 为末尾的连续序列后面，得到长度为 $dp[x-1]+1$ 的连续序列，因此更新 $dp[x]=max(dp[x],dp[x-1]+1)$。

转移时与原状态取最大值，就保留了不选择当前元素的情况。当作为前驱的状态为 $0$ 时，上述转移会得到长度为 $1$ 的序列，对应只选择当前元素的情况。

需要注意，两种转移都应使用处理当前元素之前的状态，因此必须先更新 $dp[x+1]$，再更新 $dp[x]$。如果顺序相反，刚更新的 $dp[x]$ 中可能已经包含当前元素，再用它更新 $dp[x+1]$，就会将同一个元素重复计算。

在遍历过程中维护所有状态的最大值，遍历结束后即为答案。

**代码**

```C++
class Solution {
public:
    int maxSelectedElements(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        unordered_map<int, int> dp;
        int ans = 0;
        for (int x : nums) {
            dp[x + 1] = max(dp[x + 1], dp[x] + 1);
            dp[x] = max(dp[x], dp[x - 1] + 1);
            ans = max(ans, max(dp[x], dp[x + 1]));
        }
        return ans;
    }
};
```

```Java
class Solution {
    public int maxSelectedElements(int[] nums) {
        Arrays.sort(nums);
        Map<Integer, Integer> dp = new HashMap<>();
        int ans = 0;
        for (int x : nums) {
            dp.put(x + 1, Math.max(dp.getOrDefault(x + 1, 0), dp.getOrDefault(x, 0) + 1));
            dp.put(x, Math.max(dp.getOrDefault(x, 0), dp.getOrDefault(x - 1, 0) + 1));
            ans = Math.max(ans, Math.max(dp.get(x), dp.get(x + 1)));
        }
        return ans;
    }
}
```

```Python
class Solution:
    def maxSelectedElements(self, nums: List[int]) -> int:
        nums.sort()
        dp = {}
        ans = 0
        for x in nums:
            dp[x + 1] = max(dp.get(x + 1, 0), dp.get(x, 0) + 1)
            dp[x] = max(dp.get(x, 0), dp.get(x - 1, 0) + 1)
            ans = max(ans, dp[x], dp[x + 1])
        return ans
```

```Go
func maxSelectedElements(nums []int) int {
    sort.Ints(nums)
    dp := map[int]int{}
    ans := 0
    for _, x := range nums {
        dp[x+1] = max(dp[x+1], dp[x]+1)
        dp[x] = max(dp[x], dp[x-1]+1)
        ans = max(ans, dp[x], dp[x+1])
    }
    return ans
}
```

```CSharp
public class Solution {
    public int MaxSelectedElements(int[] nums) {
        Array.Sort(nums);
        var dp = new Dictionary<int, int>();
        int ans = 0;
        foreach (int x in nums) {
            dp.TryGetValue(x - 1, out int prev);
            dp.TryGetValue(x, out int curr);
            dp.TryGetValue(x + 1, out int next);
            dp[x + 1] = Math.Max(next, curr + 1);
            dp[x] = Math.Max(curr, prev + 1);
            ans = Math.Max(ans, Math.Max(dp[x], dp[x + 1]));
        }
        return ans;
    }
}
```

```C
typedef struct {
    int key;
    int length;
    UT_hash_handle hh;
} HashEntry;

int cmp(const void* a, const void* b) {
    int x = *(const int*)a, y = *(const int*)b;
    return (x > y) - (x < y);
}

int maxSelectedElements(int* nums, int numsSize) {
    qsort(nums, numsSize, sizeof(int), cmp);
    HashEntry *dp = NULL, *entry, *tmp;
    int ans = 0;
    for (int i = 0; i < numsSize; i++) {
        // 先计算增加 1 的情况，再计算保持不变的情况。
        for (int d = 1; d >= 0; d--) {
            int key = nums[i] + d, prevKey = key - 1;
            HASH_FIND_INT(dp, &prevKey, entry);
            int length = (entry == NULL ? 0 : entry->length) + 1;

            HASH_FIND_INT(dp, &key, entry);
            if (entry == NULL) {
                entry = malloc(sizeof(HashEntry));
                entry->key = key;
                entry->length = 0;
                HASH_ADD_INT(dp, key, entry);
            }
            if (length > entry->length) {
                entry->length = length;
            }
            if (entry->length > ans) {
                ans = entry->length;
            }
        }
    }

    HASH_ITER(hh, dp, entry, tmp) {
        HASH_DEL(dp, entry);
        free(entry);
    }
    return ans;
}
```

```JavaScript
var maxSelectedElements = function(nums) {
    nums.sort((a, b) => a - b);
    const dp = new Map();
    let ans = 0;
    for (const x of nums) {
        dp.set(x + 1, Math.max(dp.get(x + 1) ?? 0, (dp.get(x) ?? 0) + 1));
        dp.set(x, Math.max(dp.get(x) ?? 0, (dp.get(x - 1) ?? 0) + 1));
        ans = Math.max(ans, dp.get(x), dp.get(x + 1));
    }
    return ans;
};
```

```TypeScript
function maxSelectedElements(nums: number[]): number {
    nums.sort((a, b) => a - b);
    const dp = new Map<number, number>();
    let ans = 0;
    for (const x of nums) {
        dp.set(x + 1, Math.max(dp.get(x + 1) ?? 0, (dp.get(x) ?? 0) + 1));
        dp.set(x, Math.max(dp.get(x) ?? 0, (dp.get(x - 1) ?? 0) + 1));
        ans = Math.max(ans, dp.get(x)!, dp.get(x + 1)!);
    }
    return ans;
}
```

```Rust
use std::collections::HashMap;

impl Solution {
    pub fn max_selected_elements(mut nums: Vec<i32>) -> i32 {
        nums.sort_unstable();
        let mut dp = HashMap::<i32, i32>::new();
        let mut ans = 0;
        for x in nums {
            let increased = dp.get(&(x + 1)).copied().unwrap_or(0)
                .max(dp.get(&x).copied().unwrap_or(0) + 1);
            dp.insert(x + 1, increased);
            let unchanged = dp.get(&x).copied().unwrap_or(0)
                .max(dp.get(&(x - 1)).copied().unwrap_or(0) + 1);
            dp.insert(x, unchanged);
            ans = ans.max(increased).max(unchanged);
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\log n)$，其中 $n$ 是数组 $nums$ 的长度。排序需要 $O(n\log n)$ 的时间。遍历时，每个元素只进行常数次哈希表操作，动态规划需要 $O(n)$ 的平均时间。
- 空间复杂度：$O(n)$。哈希表保存的状态数为 $O(n)$。
