### [替换最多一个元素后的最长等差子数组](https://leetcode.cn/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/solutions/4063462/ti-huan-zui-duo-yi-ge-yuan-su-hou-de-zui-vipq/)

#### 方法一：前后缀分解

**前言**

本题要求**最多**修改数组中的一个元素，使得修改后的数组包含尽可能长的等差子数组。

由于只能修改一个元素，因此可以将可能的修改方法分为两种：

1. **修改现有等差子数组两端的一个元素**，使其长度增加 $1$。
2. **修改两个等差子数组之间的某个元素**，尝试将左右两个等差子数组连接起来，从而得到更长的等差子数组。

第一种情况比较简单，只需要找到原数组中最长的等差子数组即可。

第二种情况则需要判断左右两个等差子数组的公差是否满足连接条件。我们可以使用前缀和后缀预处理，在 $O(1)$ 的时间内判断每个位置是否能够连接左右两侧的等差子数组。

---

**思路与算法**

我们定义如下两个数组：

- 前缀数组 $pre[i]=[length,diff]$：表示以 $nums[i]$ **结尾**的最长等差子数组的长度及其公差。
- 后缀数组 $suf[i]=[length,diff]$：表示以 $nums[i]$ **开始**的最长等差子数组的长度及其公差。

下面说明如何计算前缀数组 $pre$。

我们从左到右遍历数组 $nums$，对于当前元素 $nums[i]$，计算它与前一个元素的差值 $d=nums[i]-nums[i-1]$。

根据该差值与前一个等差子数组的公差是否相等，可以分为以下两种情况。

1. 当前元素可以加入前一个等差子数组。
    如果
    $$d=pre[i-1][1]$$
    说明 $nums[i]$ 可以直接加入以 $nums[i-1]$ 结尾的最长等差子数组，因此：
    $$pre[i]=[pre[i-1][0]+1,d]$$
    即最长等差子数组长度增加 $1$，公差保持不变。
2. 当前元素不能加入前一个等差子数组。
    如果
    $$d\ne pre[i-1][1]$$
    说明 $nums[i]$ 无法加入以 $nums[i-1]$ 结尾的最长等差子数组，前一个等差子数组将在 $i-1$ 处终止。但 nums[i-1]和 $nums[i]$ 这两个元素一定可以构成长度为 $2$ 的等差子数组，因此：
    $$pre[i]=[2,d]$$

> 对于 $i=0$，以 $nums[i]$ 结尾的最长等差子数组的长度为 $1$，不存在相邻元素，因此不存在公差。此时如果我们按定义初始化 $pre[0]=[1,d0]$，d0 应该是多少呢？ $ $
> 实际上，我们可以为 $d0$ 任意指定一个值而不影响后续的计算。这是因为无论 $d1=nums[1]-nums[0]$ 是否等于 $d0$，上面两种情况都将给出 $pre[1]=[2,d1]$。
> 在示例代码中，我们将 $pre[0]$ 初始化为：$[1,0]$。

在预处理过程中，我们可以同时得到在**不进行修改**的情况下，$nums$ 中最长等差子数组的长度 $ans$。

后缀数组 $suf$ 的计算方法与 $pre$ 完全对称，这里不再详细展开。

---

下面我们考虑如何利用以上信息快速计算最长等差子数组长度。

1. 假设在不进行修改的情况下，$nums$ 中最长等差子数组的长度 $ans=n$，我们可以直接返回 $ans$，因为我们显然无法得到更大的答案。
2. 假设在不进行修改的情况下，$nums$ 中最长等差子数组的长度 $ans<n$，我们可以通过修改操作增加最长等差子数组的长度。
    假如原数组中最长的等差子数组为 $nums[l..r]$，公差为 $d$。由于该子数组长度小于 $n$，因此在该子数组两侧，至少有一侧存在一个不属于该子数组的元素，即 $nums[l-1]$ 或 $nums[r+1]$。
    如果 $nums[l-1]$ 存在，我们可以修改：
    $$nums[l-1]\leftarrow nums[l]-d$$
    使得最长等差子数组长度增加 $1$。
    如果 $nums[r+1]$ 存在，我们可以修改：
    $$nums[r+1]\leftarrow nums[r]+d$$
    使得最长等差子数组长度增加 $1$。
    因此，我们一定可以通过修改原最长等差子数组两侧中的某个元素，使得最长等差子数组长度增加 $1$：
    $$ans\leftarrow ans+1$$
    接下来，我们只需要处理通过修改中间元素，连接左右两个等差子数组的情况。
    假设我们选择修改 $nums[i]$，其中：
    $$1\le i\le n-2$$
    其左右两侧分别存在一个等差子数组：
    - 左侧：以 $nums[i-1]$ 结尾，长度为 $pre[i-1][0]$，公差为 $pre[i-1][1]$。
    - 右侧：以 $nums[i+1]$ 开始，长度为 $suf[i+1][0]$，公差为 $suf[i+1][1]$。
    首先，我们需要确定修改后的 $nums[i]$ 应该是多少。
    由于我们希望通过修改 $nums[i]$ 连接左右两个等差子数组，因此我们必须至少使得 nums[i-1]、修改后的 $nums[i]$ 和 $nums[i+1]$ 构成等差数列，即
    $$nums[i]-nums[i-1]=nums[i+1]-nums[i]$$
    因此：
    $$nums[i]=\dfrac{nums[i-1]+nums[i+1]}{2}$$
    连接后的公差为：
    $$diff=\dfrac{nums[i+1]-nums[i-1]}{2}$$
    由于题目要求修改后的元素必须是**整数**，因此必须满足：
    $$(nums[i+1]-nums[i-1])\bmod 2=0$$
    如果不满足这个条件，当前位置就不可能同时连接左右两个相邻元素，可以直接跳过。
    当条件满足时，我们进一步将连接情况分为以下三种。
    ##### 情况一：左侧公差满足条件
    如果：
    $$pre[i-1][1]=diff$$
    说明修改 $nums[i]$ 后，可以将 $nums[i]$ 和 $nums[i+1]$ 接到左侧等差子数组的末尾。此时，新的等差子数组长度为：
    $$pre[i-1][0]+2$$
    ##### 情况二：右侧公差满足条件
    如果：
    $$suf[i+1][1]=diff$$
    说明修改 $nums[i]$ 后，可以将 $nums[i-1]$ 和 $nums[i]$ 接到右侧等差子数组的开头。此时，新的等差子数组长度为：
    $$suf[i+1][0]+2$$
    ##### 情况三：左右两侧的公差均满足条件
    如果：
    $$pre[i-1][1]=suf[i+1][1]=diff$$
    说明左右两个等差子数组的公差相同，而且修改后的 $nums[i]$ 恰好可以连接它们。因此，可以将左右两个等差子数组以及修改后的元素全部连接起来。此时，新的等差子数组长度为：
    $$pre[i-1][0]+suf[i+1][0]+1$$
    其中，额外的 $1$ 表示修改后的 $nums[i]$。
    这里需要注意，第三种情况与前两种情况并不互斥。如果左右两侧的公差均满足条件，那么前两种情况也会成立，但第三种情况可以得到更长的等差子数组。

**代码**

```C++
class Solution {
public:
    int longestArithmetic(vector<int>& nums) {
        int n = nums.size();

        // pre[i][0]：长度，pre[i][1]：公差
        auto pre = make_unique<array<int, 2>[]>(n);
        auto suf = make_unique<array<int, 2>[]>(n);

        pre[0] = {1, 0};
        int ans = 1;

        for (int i = 1; i < n; i++) {
            int d = nums[i] - nums[i - 1];

            if (i > 1 && pre[i - 1][1] == d) {
                pre[i] = {pre[i - 1][0] + 1, d};
            } else {
                pre[i] = {2, d};
            }

            ans = max(ans, pre[i][0]);
        }

        if (ans == n) return n;

        ans++;

        suf[n - 1] = {1, 0};

        for (int i = n - 2; i >= 0; i--) {
            int d = nums[i + 1] - nums[i];

            if (i < n - 2 && suf[i + 1][1] == d) {
                suf[i] = {suf[i + 1][0] + 1, d};
            } else {
                suf[i] = {2, d};
            }
        }

        for (int i = 1; i < n - 1; i++) {
            int d = nums[i + 1] - nums[i - 1];

            if (d % 2 != 0) continue;

            int diff = d / 2;

            if (pre[i - 1][1] == diff) {
                ans = max(ans, pre[i - 1][0] + 2);
            }

            if (suf[i + 1][1] == diff) {
                ans = max(ans, suf[i + 1][0] + 2);
            }

            if (pre[i - 1][1] == diff && suf[i + 1][1] == diff) {
                ans = max(ans, pre[i - 1][0] + suf[i + 1][0] + 1);
            }
        }

        return ans;
    }
};
```

```Python
class Solution:
    def longestArithmetic(self, nums: List[int]) -> int:
        n = len(nums)

        # pre[i]：以 nums[i] 结尾的最长等差子数组
        # 分别记录长度和公差
        pre = [[1, 0] for _ in range(n)]

        ans = 1

        for i in range(1, n):
            d = nums[i] - nums[i - 1]

            if pre[i - 1][1] == d:
                pre[i] = [pre[i - 1][0] + 1, d]
            else:
                pre[i] = [2, d]

            ans = max(ans, pre[i][0])

        # 整个数组已经是等差子数组
        if ans == n:
            return n

        # 修改最长等差子数组相邻的一个元素，
        # 一定可以使其长度增加 1
        ans += 1

        # suf[i]：以 nums[i] 开始的最长等差子数组
        suf = [[1, 0] for _ in range(n)]

        for i in range(n - 2, -1, -1):
            d = nums[i + 1] - nums[i]

            if suf[i + 1][1] == d:
                suf[i] = [suf[i + 1][0] + 1, d]
            else:
                suf[i] = [2, d]

        # 枚举被修改的元素
        for i in range(1, n - 1):
            d = nums[i + 1] - nums[i - 1]

            # 修改后的元素必须是整数
            if d % 2 != 0:
                continue

            diff = d // 2

            # 情况一：向左侧等差子数组末尾增加两个元素
            if pre[i - 1][1] == diff:
                ans = max(ans, pre[i - 1][0] + 2)

            # 情况二：向右侧等差子数组开头增加两个元素
            if suf[i + 1][1] == diff:
                ans = max(ans, suf[i + 1][0] + 2)

            # 情况三：连接左右两个等差子数组
            if pre[i - 1][1] == diff and suf[i + 1][1] == diff:
                ans = max(ans, pre[i - 1][0] + suf[i + 1][0] + 1)

        return ans
```

```Java
class Solution {
    public int longestArithmetic(int[] nums) {
        int n = nums.length;

        // pre[i]：以 nums[i] 结尾的最长等差子数组
        // 分别记录长度和公差
        int[][] pre = new int[n][2];

        pre[0][0] = 1;

        int ans = 1;

        for (int i = 1; i < n; i++) {
            int d = nums[i] - nums[i - 1];

            if (i > 1 && pre[i - 1][1] == d) {
                pre[i][0] = pre[i - 1][0] + 1;
            } else {
                pre[i][0] = 2;
            }

            pre[i][1] = d;
            ans = Math.max(ans, pre[i][0]);
        }

        // 整个数组已经是等差子数组
        if (ans == n) {
            return n;
        }

        // 修改最长等差子数组相邻的一个元素，
        // 一定可以使其长度增加 1
        ans++;

        // suf[i]：以 nums[i] 开始的最长等差子数组
        int[][] suf = new int[n][2];

        suf[n - 1][0] = 1;

        for (int i = n - 2; i >= 0; i--) {
            int d = nums[i + 1] - nums[i];

            if (i < n - 2 && suf[i + 1][1] == d) {
                suf[i][0] = suf[i + 1][0] + 1;
            }
            else {
                suf[i][0] = 2;
            }

            suf[i][1] = d;
        }

        // 枚举被修改的元素
        for (int i = 1; i < n - 1; i++) {
            int d = nums[i + 1] - nums[i - 1];

            // 修改后的元素必须是整数
            if (d % 2 != 0) {
                continue;
            }

            int diff = d / 2;

            // 情况一：向左侧等差子数组末尾增加两个元素
            if (pre[i - 1][1] == diff) {
                ans = Math.max(ans, pre[i - 1][0] + 2);
            }

            // 情况二：向右侧等差子数组开头增加两个元素
            if (suf[i + 1][1] == diff) {
                ans = Math.max(ans, suf[i + 1][0] + 2);
            }

            // 情况三：连接左右两个等差子数组
            if (pre[i - 1][1] == diff && suf[i + 1][1] == diff) {
                ans = Math.max(ans, pre[i - 1][0] + suf[i + 1][0] + 1);
            }
        }

        return ans;
    }
}
```

```JavaScript
var longestArithmetic = function(nums) {
    const n = nums.length;

    // pre[i]：以 nums[i] 结尾的最长等差子数组
    // 分别记录长度和公差
    const pre = Array.from(
        {length: n}, () => [1, 0]
    );

    let ans = 1;

    for (let i = 1; i < n; i++) {
        const d = nums[i] - nums[i - 1];

        if (pre[i - 1][1] === d) {
            pre[i] = [pre[i - 1][0] + 1, d];
        }
        else {
            pre[i] = [2, d];
        }

        ans = Math.max(ans, pre[i][0]);
    }

    // 整个数组已经是等差子数组
    if (ans === n) {
        return n;
    }

    // 修改最长等差子数组相邻的一个元素，
    // 一定可以使其长度增加 1
    ans++;

    // suf[i]：以 nums[i] 开始的最长等差子数组
    const suf = Array.from(
        {length: n}, () => [1, 0]
    );

    for (let i = n - 2; i >= 0; i--) {
        const d = nums[i + 1] - nums[i];

        if (suf[i + 1][1] === d) {
            suf[i] = [suf[i + 1][0] + 1, d];
        }
        else {
            suf[i] = [2, d];
        }
    }

    // 枚举被修改的元素
    for (let i = 1; i < n - 1; i++) {
        const d = nums[i + 1] - nums[i - 1];

        // 修改后的元素必须是整数
        if (d % 2 !== 0) {
            continue;
        }

        const diff = d / 2;

        // 情况一：向左侧等差子数组末尾增加两个元素
        if (pre[i - 1][1] === diff) {
            ans = Math.max(ans, pre[i - 1][0] + 2);
        }

        // 情况二：向右侧等差子数组开头增加两个元素
        if (suf[i + 1][1] === diff) {
            ans = Math.max(ans, suf[i + 1][0] + 2);
        }

        // 情况三：连接左右两个等差子数组
        if (pre[i - 1][1] === diff && suf[i + 1][1] === diff) {
            ans = Math.max(ans, pre[i - 1][0] + suf[i + 1][0] + 1);
        }
    }

    return ans;
};
```

```CSharp
public class Solution {
    public int LongestArithmetic(int[] nums) {
        int n = nums.Length;

        // pre[i][0]：长度，pre[i][1]：公差
        var pre = new int[n, 2];
        var suf = new int[n, 2];

        pre[0, 0] = 1;
        pre[0, 1] = 0;
        int ans = 1;

        for (int i = 1; i < n; i++) {
            int d = nums[i] - nums[i - 1];

            if (i > 1 && pre[i - 1, 1] == d) {
                pre[i, 0] = pre[i - 1, 0] + 1;
                pre[i, 1] = d;
            } else {
                pre[i, 0] = 2;
                pre[i, 1] = d;
            }

            ans = Math.Max(ans, pre[i, 0]);
        }

        if (ans == n) {
            return n;
        }
        ans++;

        suf[n - 1, 0] = 1;
        suf[n - 1, 1] = 0;

        for (int i = n - 2; i >= 0; i--) {
            int d = nums[i + 1] - nums[i];

            if (i < n - 2 && suf[i + 1, 1] == d) {
                suf[i, 0] = suf[i + 1, 0] + 1;
                suf[i, 1] = d;
            } else {
                suf[i, 0] = 2;
                suf[i, 1] = d;
            }
        }

        for (int i = 1; i < n - 1; i++) {
            int d = nums[i + 1] - nums[i - 1];

            if (d % 2 != 0) {
                continue;
            }
            int diff = d / 2;

            if (pre[i - 1, 1] == diff) {
                ans = Math.Max(ans, pre[i - 1, 0] + 2);
            }

            if (suf[i + 1, 1] == diff) {
                ans = Math.Max(ans, suf[i + 1, 0] + 2);
            }

            if (pre[i - 1, 1] == diff && suf[i + 1, 1] == diff) {
                ans = Math.Max(ans, pre[i - 1, 0] + suf[i + 1, 0] + 1);
            }
        }

        return ans;
    }
}
```

```Go
func longestArithmetic(nums []int) int {
    n := len(nums)

    // pre[i][0]：长度，pre[i][1]：公差
    pre := make([][2]int, n)
    suf := make([][2]int, n)

    pre[0] = [2]int{1, 0}
    ans := 1

    for i := 1; i < n; i++ {
        d := nums[i] - nums[i-1]

        if i > 1 && pre[i-1][1] == d {
            pre[i] = [2]int{pre[i-1][0] + 1, d}
        } else {
            pre[i] = [2]int{2, d}
        }

        if pre[i][0] > ans {
            ans = pre[i][0]
        }
    }

    if ans == n {
        return n
    }

    ans++

    suf[n-1] = [2]int{1, 0}

    for i := n - 2; i >= 0; i-- {
        d := nums[i+1] - nums[i]

        if i < n-2 && suf[i+1][1] == d {
            suf[i] = [2]int{suf[i+1][0] + 1, d}
        } else {
            suf[i] = [2]int{2, d}
        }
    }

    for i := 1; i < n-1; i++ {
        d := nums[i+1] - nums[i-1]

        if d%2 != 0 {
            continue
        }

        diff := d / 2

        if pre[i-1][1] == diff {
            if pre[i-1][0]+2 > ans {
                ans = pre[i-1][0] + 2
            }
        }

        if suf[i+1][1] == diff {
            if suf[i+1][0]+2 > ans {
                ans = suf[i+1][0] + 2
            }
        }

        if pre[i-1][1] == diff && suf[i+1][1] == diff {
            if pre[i-1][0]+suf[i+1][0]+1 > ans {
                ans = pre[i-1][0] + suf[i+1][0] + 1
            }
        }
    }

    return ans
}
```

```C
int longestArithmetic(int* nums, int numsSize) {
    int n = numsSize;

    // pre[i][0]：长度，pre[i][1]：公差
    int (*pre)[2] = malloc(sizeof(int[2]) * n);

    pre[0][0] = 1;
    pre[0][1] = 0;
    int ans = 1;

    for (int i = 1; i < n; i++) {
        int d = nums[i] - nums[i - 1];

        if (i > 1 && pre[i - 1][1] == d) {
            pre[i][0] = pre[i - 1][0] + 1;
            pre[i][1] = d;
        } else {
            pre[i][0] = 2;
            pre[i][1] = d;
        }

        if (pre[i][0] > ans) ans = pre[i][0];
    }

    if (ans == n) {
        free(pre);
        return n;
    }

    ans++;

    int (*suf)[2] = malloc(sizeof(int[2]) * n);

    suf[n - 1][0] = 1;
    suf[n - 1][1] = 0;

    for (int i = n - 2; i >= 0; i--) {
        int d = nums[i + 1] - nums[i];

        if (i < n - 2 && suf[i + 1][1] == d) {
            suf[i][0] = suf[i + 1][0] + 1;
            suf[i][1] = d;
        } else {
            suf[i][0] = 2;
            suf[i][1] = d;
        }
    }

    for (int i = 1; i < n - 1; i++) {
        int d = nums[i + 1] - nums[i - 1];

        if (d % 2 != 0) {
            continue;
        }
        int diff = d / 2;

        if (pre[i - 1][1] == diff) {
            if (pre[i - 1][0] + 2 > ans) ans = pre[i - 1][0] + 2;
        }

        if (suf[i + 1][1] == diff) {
            if (suf[i + 1][0] + 2 > ans) ans = suf[i + 1][0] + 2;
        }

        if (pre[i - 1][1] == diff && suf[i + 1][1] == diff) {
            if (pre[i - 1][0] + suf[i + 1][0] + 1 > ans)
                ans = pre[i - 1][0] + suf[i + 1][0] + 1;
        }
    }

    free(pre);
    free(suf);
    return ans;
}
```

```TypeScript
function longestArithmetic(nums: number[]): number {
    const n = nums.length;

    // pre[i][0]：长度，pre[i][1]：公差
    const pre: number[][] = Array.from({ length: n }, () => [0, 0]);
    const suf: number[][] = Array.from({ length: n }, () => [0, 0]);

    pre[0] = [1, 0];
    let ans = 1;

    for (let i = 1; i < n; i++) {
        const d = nums[i] - nums[i - 1];

        if (i > 1 && pre[i - 1][1] === d) {
            pre[i] = [pre[i - 1][0] + 1, d];
        } else {
            pre[i] = [2, d];
        }

        ans = Math.max(ans, pre[i][0]);
    }

    if (ans === n) {
        return n;
    }
    ans++;

    suf[n - 1] = [1, 0];

    for (let i = n - 2; i >= 0; i--) {
        const d = nums[i + 1] - nums[i];

        if (i < n - 2 && suf[i + 1][1] === d) {
            suf[i] = [suf[i + 1][0] + 1, d];
        } else {
            suf[i] = [2, d];
        }
    }

    for (let i = 1; i < n - 1; i++) {
        const d = nums[i + 1] - nums[i - 1];

        if (d % 2 !== 0) {
            continue;
        }
        const diff = d / 2;

        if (pre[i - 1][1] === diff) {
            ans = Math.max(ans, pre[i - 1][0] + 2);
        }

        if (suf[i + 1][1] === diff) {
            ans = Math.max(ans, suf[i + 1][0] + 2);
        }

        if (pre[i - 1][1] === diff && suf[i + 1][1] === diff) {
            ans = Math.max(ans, pre[i - 1][0] + suf[i + 1][0] + 1);
        }
    }

    return ans;
}
```

```Rust
impl Solution {
    pub fn longest_arithmetic(nums: Vec<i32>) -> i32 {
        let n = nums.len();

        // pre[i]：(长度, 公差)
        let mut pre = vec![[0i32; 2]; n];
        let mut suf = vec![[0i32; 2]; n];

        pre[0] = [1, 0];
        let mut ans = 1i32;

        for i in 1..n {
            let d = nums[i] - nums[i - 1];

            if i > 1 && pre[i - 1][1] == d {
                pre[i] = [pre[i - 1][0] + 1, d];
            } else {
                pre[i] = [2, d];
            }

            ans = ans.max(pre[i][0]);
        }

        if ans == n as i32 {
            return n as i32;
        }

        ans += 1;

        suf[n - 1] = [1, 0];

        for i in (0..n - 1).rev() {
            let d = nums[i + 1] - nums[i];

            if i < n - 2 && suf[i + 1][1] == d {
                suf[i] = [suf[i + 1][0] + 1, d];
            } else {
                suf[i] = [2, d];
            }
        }

        for i in 1..n - 1 {
            let d = nums[i + 1] - nums[i - 1];

            if d % 2 != 0 {
                continue;
            }

            let diff = d / 2;

            if pre[i - 1][1] == diff {
                ans = ans.max(pre[i - 1][0] + 2);
            }

            if suf[i + 1][1] == diff {
                ans = ans.max(suf[i + 1][0] + 2);
            }

            if pre[i - 1][1] == diff && suf[i + 1][1] == diff {
                ans = ans.max(pre[i - 1][0] + suf[i + 1][0] + 1);
            }
        }

        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 为数组 $nums$ 的长度。前后缀预处理以及枚举修改位置分别遍历数组一次，每个位置只进行常数次判断。
- 空间复杂度：$O(n)$。使用两个长度为 $n$ 的数组 $pre$ 和 $suf$ 保存预处理结果。
