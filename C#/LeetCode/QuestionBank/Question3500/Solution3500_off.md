### [将数组分割为子数组的最小代价](https://leetcode.cn/problems/minimum-cost-to-divide-array-into-subarrays/solutions/4065808/jiang-shu-zu-fen-ge-wei-zi-shu-zu-de-zui-ingr/)

#### 方法一：动态规划 + 费用提前计算

**思路与算法**

设 $S[i]=\sum_{t=0}^{i-1}nums[t]$、$C[i]=\sum_{t=0}^{i-1}cost[t]$ 分别为 $nums$ 和 $cost$ 的前缀和（$S[0]=C[0]=0$）。若第 $t$ 个子数组为 $[l_t,r_t]$，其代价为：

$$(S[r_t+1]+k\cdot t)\cdot (C[r_t+1]-C[l_t])$$

如果直接记录段数 $t$，朴素动态规划需要 $O(n^3)$ 时间。下面通过等式变换消去代价中的段数 $t$。

设共分成 $m$ 段，第 $t$ 段为 $[l_t,r_t]$，其中 $l_1=0$，$r_m=n-1$，且 $l_{t+1}=r_t+1$。总代价可以拆成两部分：

$$total=\underbrace{\sum\limits_{t=1}^{m}S[r_t+1]\cdot (C[r_t+1]-C[l_t])}_{第一部分}+\underbrace{k\cdot \sum\limits_{t=1}^{m}t\cdot (C[r_t+1]-C[l_t])}_{第二部分}$$

第一部分只和每一段自己的左右端点有关，不用处理。难点在第二部分的系数 $t$。记 $A_t=C[r_t+1]-C[l_t]$ 为第 $t$ 段的 $cost$ 之和，把 $t$ 写成 $t$ 个 $1$ 相加，即 $t=\sum_{u=1}^{t}1$，再交换求和顺序：

$$\sum\limits_{t=1}^{m}t\cdot A_t=\sum\limits_{t=1}^{m}\sum\limits_{u=1}^{t}A_t=\sum\limits_{u=1}^{m}\sum\limits_{t=u}^{m}A_t$$

由于第 $u,u+1,\dots ,m$ 段首尾相接，正好覆盖区间 $[l_u,n-1]$，因此内层和 $\sum_{t=u}^{m}A_t=C[n]-C[l_u]$。代回得到：

$$\sum\limits_{t=1}^{m}t\cdot A_t=\sum\limits_{u=1}^{m}(C[n]-C[l_u])$$

例如 $m=3$ 时：$1\cdot A_1+2\cdot A_2+3\cdot A_3=(A_1+A_2+A_3)+(A_2+A_3)+A_3$，三个括号分别是从 $l_1$、$l_2$、$l_3$ 开始的后缀 $cost$ 之和。

于是总代价可以改写为：

$$total=\sum\limits_{t=1}^{m}[S[r_t+1]\cdot (C[r_t+1]-C[l_t])+k\cdot (C[n]-C[l_t])]$$

此时每一段的代价**只依赖于该段的左右端点 $l_t,r_t$，与它是第几段无关**。直观上看：每从下标 $l$ 开启一个新子数组，就给后缀 $[l,n-1]$ 中的每个元素多加一份 $k\cdot cost$。所以可以在开启这一段时，把这笔费用 $k\cdot (C[n]-C[l])$ **提前计算**进来，这就是「费用提前计算」。

利用上述变换即可消去段数维度 $t$。定义 $f[i]$ 表示将前 $i$ 个元素分割成若干段时，按上式改写后各段代价之和的最小值，初始 $f[0]=0$。当 $i=n$ 时，改写后的总和与原总代价恒等，因此 $f[n]$ 就是答案。枚举最后一段 $[j,i-1]$（0\le $j<i$），有转移方程：

$$f[i]=0\le j<imin{f[j]+S[i]\cdot (C[i]-C[j])+k\cdot (C[n]-C[j])}$$

最终答案为 $f[n]$。

**代码**

```C++
class Solution {
public:
    long long minimumCost(vector<int>& nums, vector<int>& cost, int k) {
        int n = (int)nums.size();
        vector<long long> s(n + 1, 0), c(n + 1, 0);
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        vector<long long> f(n + 1, LLONG_MAX);
        f[0] = 0;
        for (int i = 1; i <= n; ++i) {
            for (int j = 0; j < i; ++j) {
                long long val = f[j] + s[i] * (c[i] - c[j]) + 1LL * k * (c[n] - c[j]);
                f[i] = min(f[i], val);
            }
        }
        return f[n];
    }
};
```

```Java
class Solution {
    public long minimumCost(int[] nums, int[] cost, int k) {
        int n = nums.length;
        long[] s = new long[n + 1];
        long[] c = new long[n + 1];
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        long[] f = new long[n + 1];
        Arrays.fill(f, Long.MAX_VALUE);
        f[0] = 0;
        for (int i = 1; i <= n; ++i) {
            for (int j = 0; j < i; ++j) {
                long val = f[j] + s[i] * (c[i] - c[j]) + (long) k * (c[n] - c[j]);
                f[i] = Math.min(f[i], val);
            }
        }
        return f[n];
    }
}
```

```Python
class Solution:
    def minimumCost(self, nums: List[int], cost: List[int], k: int) -> int:
        n = len(nums)
        s = [0] * (n + 1)
        c = [0] * (n + 1)
        for i in range(n):
            s[i + 1] = s[i] + nums[i]
            c[i + 1] = c[i] + cost[i]

        f = [0] * (n + 1)
        for i in range(1, n + 1):
            f[i] = min(
                f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j])
                for j in range(i)
            )
        return f[n]
```

```CSharp
public class Solution {
    public long MinimumCost(int[] nums, int[] cost, int k) {
        int n = nums.Length;
        long[] s = new long[n + 1];
        long[] c = new long[n + 1];
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        long[] f = new long[n + 1];
        Array.Fill(f, long.MaxValue);
        f[0] = 0;
        for (int i = 1; i <= n; ++i) {
            for (int j = 0; j < i; ++j) {
                long val = f[j] + s[i] * (c[i] - c[j]) + (long)k * (c[n] - c[j]);
                f[i] = Math.Min(f[i], val);
            }
        }
        return f[n];
    }
}
```

```Go
func minimumCost(nums []int, cost []int, k int) int64 {
    n := len(nums)
    s := make([]int64, n+1)
    c := make([]int64, n+1)
    for i := 0; i < n; i++ {
        s[i+1] = s[i] + int64(nums[i])
        c[i+1] = c[i] + int64(cost[i])
    }

    const inf int64 = 1 << 62
    f := make([]int64, n+1)
    for i := 1; i <= n; i++ {
        f[i] = inf
        for j := 0; j < i; j++ {
            val := f[j] + s[i]*(c[i]-c[j]) + int64(k)*(c[n]-c[j])
            if val < f[i] {
                f[i] = val
            }
        }
    }
    return f[n]
}
```

```C
long long minimumCost(int* nums, int numsSize, int* cost, int costSize, int k) {
    (void)costSize;
    int n = numsSize;
    long long* s = (long long*)calloc(n + 1, sizeof(long long));
    long long* c = (long long*)calloc(n + 1, sizeof(long long));
    long long* f = (long long*)malloc((n + 1) * sizeof(long long));

    for (int i = 0; i < n; ++i) {
        s[i + 1] = s[i] + nums[i];
        c[i + 1] = c[i] + cost[i];
    }

    f[0] = 0;
    for (int i = 1; i <= n; ++i) {
        f[i] = LLONG_MAX;
        for (int j = 0; j < i; ++j) {
            long long val = f[j] + s[i] * (c[i] - c[j]) + 1LL * k * (c[n] - c[j]);
            if (val < f[i]) {
                f[i] = val;
            }
        }
    }

    long long ans = f[n];
    free(s);
    free(c);
    free(f);
    return ans;
}
```

```JavaScript
var minimumCost = function(nums, cost, k) {
    const n = nums.length;
    const s = new Array(n + 1).fill(0);
    const c = new Array(n + 1).fill(0);
    for (let i = 0; i < n; ++i) {
        s[i + 1] = s[i] + nums[i];
        c[i + 1] = c[i] + cost[i];
    }

    const f = new Array(n + 1).fill(Infinity);
    f[0] = 0;
    for (let i = 1; i <= n; ++i) {
        for (let j = 0; j < i; ++j) {
            const val = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j]);
            if (val < f[i]) {
                f[i] = val;
            }
        }
    }
    return f[n];
};
```

```TypeScript
function minimumCost(nums: number[], cost: number[], k: number): number {
    const n = nums.length;
    const s = new Array<number>(n + 1).fill(0);
    const c = new Array<number>(n + 1).fill(0);
    for (let i = 0; i < n; ++i) {
        s[i + 1] = s[i] + nums[i];
        c[i + 1] = c[i] + cost[i];
    }

    const f = new Array<number>(n + 1).fill(Infinity);
    f[0] = 0;
    for (let i = 1; i <= n; ++i) {
        for (let j = 0; j < i; ++j) {
            const val = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j]);
            if (val < f[i]) {
                f[i] = val;
            }
        }
    }
    return f[n];
}
```

```Rust
impl Solution {
    pub fn minimum_cost(nums: Vec<i32>, cost: Vec<i32>, k: i32) -> i64 {
        let n = nums.len();
        let k = i64::from(k);
        let mut s = vec![0_i64; n + 1];
        let mut c = vec![0_i64; n + 1];
        for i in 0..n {
            s[i + 1] = s[i] + i64::from(nums[i]);
            c[i + 1] = c[i] + i64::from(cost[i]);
        }

        let mut f = vec![i64::MAX; n + 1];
        f[0] = 0;
        for i in 1..=n {
            for j in 0..i {
                let val = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j]);
                f[i] = f[i].min(val);
            }
        }
        f[n]
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n^2)$，其中 $n$ 是 $nums$ 的长度。预处理前缀和需要 $O(n)$，动态规划共有 $n$ 个状态，每个状态需要 $O(i)$ 时间枚举转移点 $j$，总时间复杂度为 $O(n^2)$。
- 空间复杂度：$O(n)$。前缀和数组 $S$、$C$ 以及动态规划数组 $f$ 均需要 $O(n)$ 的空间。

#### 方法二：斜率优化（单调队列维护下凸壳）

**前置知识**

本解法涉及「斜率优化动态规划（凸包优化）」，原理可参考「[斜率优化 - OI Wiki](https://leetcode.cn/link/?target=https%3A%2F%2Foi-wiki.org%2Fdp%2Fopt%2Fslope%2F)」。

**思路与算法**

将方法一的转移方程整理为：

$$f[i]=S[i]\cdot C[i]+k\cdot C[n]+\mathop{min}\limits_{0\le j<i}{f[j]-(S[i]+k)\cdot C[j]}$$

把每个决策 $j$ 看作平面上的点 $P_j=(C[j],f[j])$，查询斜率为 $K_i=S[i]+k$，最小化 $f[j]-K_i\cdot C[j]$ 等价于求斜率为 $K_i$ 的直线经过哪个点时纵截距最小，最优决策必然位于所有候选点的**下凸壳**上。

由于 $nums[t]\ge 1$、$cost[t]\ge 1$，横坐标 $C[j]$ 与查询斜率 $K_i$ 均严格递增，因此可以用单调队列 $q$ 维护下凸壳：

- **队首弹出（求最优决策）**：若队首两点 $a,b$ 满足 $f[b]-f[a]\le K_i\cdot (C[b]-C[a])$，说明 $b$ 不劣于 $a$ 且此后 $a$ 永不再优，弹出队首；循环结束后队首即为最优转移点 $j$。
- **队尾弹出（维护下凸壳）**：插入新点 $i$ 前，若队尾两点 $a,b$ 与 $i$ 满足斜率非严格递增，即 $(f[b]-f[a])(C[i]-C[b])\ge (f[i]-f[b])(C[b]-C[a])$，则 $b$ 不在下凸壳上，弹出队尾，最后将 $i$ 入队。

**代码**

```C++
class Solution {
public:
    long long minimumCost(vector<int>& nums, vector<int>& cost, int k) {
        int n = (int)nums.size();
        vector<long long> s(n + 1, 0), c(n + 1, 0);
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        vector<long long> f(n + 1, 0);
        vector<int> q(n + 1);
        int head = 0, tail = 0;
        q[tail++] = 0;

        for (int i = 1; i <= n; ++i) {
            long long slope = s[i] + k;
            while (tail - head >= 2) {
                int a = q[head], b = q[head + 1];
                if (f[b] - f[a] <= slope * (c[b] - c[a])) {
                    ++head;
                } else {
                    break;
                }
            }

            int j = q[head];
            f[i] = f[j] + s[i] * (c[i] - c[j]) + 1LL * k * (c[n] - c[j]);

            while (tail - head >= 2) {
                int a = q[tail - 2], b = q[tail - 1];
                if ((f[b] - f[a]) * (c[i] - c[b]) >= (f[i] - f[b]) * (c[b] - c[a])) {
                    --tail;
                } else {
                    break;
                }
            }
            q[tail++] = i;
        }
        return f[n];
    }
};
```

```Java
class Solution {
    public long minimumCost(int[] nums, int[] cost, int k) {
        int n = nums.length;
        long[] s = new long[n + 1];
        long[] c = new long[n + 1];
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        long[] f = new long[n + 1];
        int[] q = new int[n + 1];
        int head = 0, tail = 0;
        q[tail++] = 0;

        for (int i = 1; i <= n; ++i) {
            long slope = s[i] + k;
            while (tail - head >= 2) {
                int a = q[head], b = q[head + 1];
                if (f[b] - f[a] <= slope * (c[b] - c[a])) {
                    ++head;
                } else {
                    break;
                }
            }

            int j = q[head];
            f[i] = f[j] + s[i] * (c[i] - c[j]) + (long) k * (c[n] - c[j]);

            while (tail - head >= 2) {
                int a = q[tail - 2], b = q[tail - 1];
                if ((f[b] - f[a]) * (c[i] - c[b]) >= (f[i] - f[b]) * (c[b] - c[a])) {
                    --tail;
                } else {
                    break;
                }
            }
            q[tail++] = i;
        }
        return f[n];
    }
}
```

```Python
class Solution:
    def minimumCost(self, nums: List[int], cost: List[int], k: int) -> int:
        n = len(nums)
        s = [0] * (n + 1)
        c = [0] * (n + 1)
        for i in range(n):
            s[i + 1] = s[i] + nums[i]
            c[i + 1] = c[i] + cost[i]

        f = [0] * (n + 1)
        q = [0] * (n + 1)
        head = 0
        tail = 1

        for i in range(1, n + 1):
            slope = s[i] + k
            while tail - head >= 2:
                a, b = q[head], q[head + 1]
                if f[b] - f[a] <= slope * (c[b] - c[a]):
                    head += 1
                else:
                    break

            j = q[head]
            f[i] = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j])

            while tail - head >= 2:
                a, b = q[tail - 2], q[tail - 1]
                if (f[b] - f[a]) * (c[i] - c[b]) >= (f[i] - f[b]) * (c[b] - c[a]):
                    tail -= 1
                else:
                    break
            q[tail] = i
            tail += 1

        return f[n]
```

```CSharp
public class Solution {
    public long MinimumCost(int[] nums, int[] cost, int k) {
        int n = nums.Length;
        long[] s = new long[n + 1];
        long[] c = new long[n + 1];
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        long[] f = new long[n + 1];
        int[] q = new int[n + 1];
        int head = 0, tail = 0;
        q[tail++] = 0;

        for (int i = 1; i <= n; ++i) {
            long slope = s[i] + k;
            while (tail - head >= 2) {
                int a = q[head], b = q[head + 1];
                if (f[b] - f[a] <= slope * (c[b] - c[a])) {
                    ++head;
                } else {
                    break;
                }
            }

            int j = q[head];
            f[i] = f[j] + s[i] * (c[i] - c[j]) + (long)k * (c[n] - c[j]);

            while (tail - head >= 2) {
                int a = q[tail - 2], b = q[tail - 1];
                if ((f[b] - f[a]) * (c[i] - c[b]) >= (f[i] - f[b]) * (c[b] - c[a])) {
                    --tail;
                } else {
                    break;
                }
            }
            q[tail++] = i;
        }
        return f[n];
    }
}
```

```Go
func minimumCost(nums []int, cost []int, k int) int64 {
    n := len(nums)
    s := make([]int64, n+1)
    c := make([]int64, n+1)
    for i := 0; i < n; i++ {
        s[i+1] = s[i] + int64(nums[i])
        c[i+1] = c[i] + int64(cost[i])
    }

    f := make([]int64, n+1)
    q := make([]int, n+1)
    head, tail := 0, 1

    for i := 1; i <= n; i++ {
        slope := s[i] + int64(k)
        for tail-head >= 2 {
            a, b := q[head], q[head+1]
            if f[b]-f[a] <= slope*(c[b]-c[a]) {
                head++
            } else {
                break
            }
        }

        j := q[head]
        f[i] = f[j] + s[i]*(c[i]-c[j]) + int64(k)*(c[n]-c[j])

        for tail-head >= 2 {
            a, b := q[tail-2], q[tail-1]
            if (f[b]-f[a])*(c[i]-c[b]) >= (f[i]-f[b])*(c[b]-c[a]) {
                tail--
            } else {
                break
            }
        }
        q[tail] = i
        tail++
    }
    return f[n]
}
```

```C
long long minimumCost(int* nums, int numsSize, int* cost, int costSize, int k) {
    (void)costSize;
    int n = numsSize;
    long long* s = (long long*)calloc(n + 1, sizeof(long long));
    long long* c = (long long*)calloc(n + 1, sizeof(long long));
    long long* f = (long long*)calloc(n + 1, sizeof(long long));
    int* q = (int*)malloc((n + 1) * sizeof(int));

    for (int i = 0; i < n; ++i) {
        s[i + 1] = s[i] + nums[i];
        c[i + 1] = c[i] + cost[i];
    }

    int head = 0, tail = 0;
    q[tail++] = 0;

    for (int i = 1; i <= n; ++i) {
        long long slope = s[i] + k;
        while (tail - head >= 2) {
            int a = q[head], b = q[head + 1];
            if (f[b] - f[a] <= slope * (c[b] - c[a])) {
                ++head;
            } else {
                break;
            }
        }

        int j = q[head];
        f[i] = f[j] + s[i] * (c[i] - c[j]) + 1LL * k * (c[n] - c[j]);

        while (tail - head >= 2) {
            int a = q[tail - 2], b = q[tail - 1];
            if ((f[b] - f[a]) * (c[i] - c[b]) >= (f[i] - f[b]) * (c[b] - c[a])) {
                --tail;
            } else {
                break;
            }
        }
        q[tail++] = i;
    }

    long long ans = f[n];
    free(s);
    free(c);
    free(f);
    free(q);
    return ans;
}
```

```JavaScript
var minimumCost = function(nums, cost, k) {
    const n = nums.length;
    const s = new Array(n + 1).fill(0);
    const c = new Array(n + 1).fill(0);
    for (let i = 0; i < n; ++i) {
        s[i + 1] = s[i] + nums[i];
        c[i + 1] = c[i] + cost[i];
    }

    const f = new Array(n + 1).fill(0);
    const q = new Int32Array(n + 1);
    let head = 0, tail = 1;

    for (let i = 1; i <= n; ++i) {
        const slope = s[i] + k;
        while (tail - head >= 2) {
            const a = q[head], b = q[head + 1];
            if (f[b] - f[a] <= slope * (c[b] - c[a])) {
                ++head;
            } else {
                break;
            }
        }

        const j = q[head];
        f[i] = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j]);

        while (tail - head >= 2) {
            const a = q[tail - 2], b = q[tail - 1];
            if (BigInt(f[b] - f[a]) * BigInt(c[i] - c[b]) >= BigInt(f[i] - f[b]) * BigInt(c[b] - c[a])) {
                --tail;
            } else {
                break;
            }
        }
        q[tail++] = i;
    }
    return f[n];
};
```

```TypeScript
function minimumCost(nums: number[], cost: number[], k: number): number {
    const n = nums.length;
    const s = new Array<number>(n + 1).fill(0);
    const c = new Array<number>(n + 1).fill(0);
    for (let i = 0; i < n; ++i) {
        s[i + 1] = s[i] + nums[i];
        c[i + 1] = c[i] + cost[i];
    }

    const f = new Array<number>(n + 1).fill(0);
    const q = new Int32Array(n + 1);
    let head = 0, tail = 1;

    for (let i = 1; i <= n; ++i) {
        const slope = s[i] + k;
        while (tail - head >= 2) {
            const a = q[head], b = q[head + 1];
            if (f[b] - f[a] <= slope * (c[b] - c[a])) {
                ++head;
            } else {
                break;
            }
        }

        const j = q[head];
        f[i] = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j]);

        while (tail - head >= 2) {
            const a = q[tail - 2], b = q[tail - 1];
            if (BigInt(f[b] - f[a]) * BigInt(c[i] - c[b]) >= BigInt(f[i] - f[b]) * BigInt(c[b] - c[a])) {
                --tail;
            } else {
                break;
            }
        }
        q[tail++] = i;
    }
    return f[n];
}
```

```Rust
impl Solution {
    pub fn minimum_cost(nums: Vec<i32>, cost: Vec<i32>, k: i32) -> i64 {
        let n = nums.len();
        let k = i64::from(k);
        let mut s = vec![0_i64; n + 1];
        let mut c = vec![0_i64; n + 1];
        for i in 0..n {
            s[i + 1] = s[i] + i64::from(nums[i]);
            c[i + 1] = c[i] + i64::from(cost[i]);
        }

        let mut f = vec![0_i64; n + 1];
        let mut q = vec![0_usize; n + 1];
        let (mut head, mut tail) = (0_usize, 1_usize);

        for i in 1..=n {
            let slope = s[i] + k;
            while tail - head >= 2 {
                let (a, b) = (q[head], q[head + 1]);
                if f[b] - f[a] <= slope * (c[b] - c[a]) {
                    head += 1;
                } else {
                    break;
                }
            }

            let j = q[head];
            f[i] = f[j] + s[i] * (c[i] - c[j]) + k * (c[n] - c[j]);

            while tail - head >= 2 {
                let (a, b) = (q[tail - 2], q[tail - 1]);
                if (f[b] - f[a]) * (c[i] - c[b]) >= (f[i] - f[b]) * (c[b] - c[a]) {
                    tail -= 1;
                } else {
                    break;
                }
            }
            q[tail] = i;
            tail += 1;
        }
        f[n]
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是 $nums$ 的长度。预处理前缀和需要 $O(n)$；在单调队列维护下凸壳的过程中，每个下标 $i\in [0,n]$ 至多入队一次、出队一次，因此动态规划的总时间复杂度为 $O(n)$。
- 空间复杂度：$O(n)$。前缀和数组 S、C、动态规划数组 $f$ 以及单调队列 $q$ 均只需要 $O(n)$ 的空间。
