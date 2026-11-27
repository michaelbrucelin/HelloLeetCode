### [购买最多物品数目 II](https://leetcode.cn/problems/maximum-number-of-items-from-sale-ii/solutions/4059757/gou-mai-zui-duo-wu-pin-shu-mu-ii-by-leet-5nbj/)

#### 方法一：调和级数 + 贪心

**思路与算法**

在本题中，购买的**每一份**物品 $i$ 最多只能赠送 $1$ 份满足条件的其他物品 $j$，且每个有序对 $(i,j)$ 至多触发 $1$ 次赠送。

设满足 $j\ne i$ 且 $factor_i\vert factorj$ 的下标 $j$ 的个数为 $c_i$。那么购买物品 $i$ 的收益可以分为两个阶段：

- **前 $c_i$ 份**：每购买 $1$ 份物品 $i$（花费 $price_i$），除了得到 $1$ 份物品 $i$ 外，还能搭配 $1$ 个尚未配对的满足条件的 $j$ 免费获得 $1$ 份物品 $j$。也就是说，前 $c_i$ 份每次花费 $price_i$ 可获得 **2 份**物品（相当于拥有 $c_i$ 次“买一送一”的配额）。
- **第 $c_i+1$ 份及以后**：所有满足条件的 $j$ 均已赠送完毕，继续购买每次花费 $price_i$ 只能获得 **1 份**物品。

**第一步：利用调和级数预处理 $c_i$**

由于 $n\le 10^5$，直接二重循环统计 $c_i$ 会超时。注意到 $1\le factor_i\le n$，设最大因子值为 $M=max_ifactor_i$，我们可以先用数组 $freq[x]$统计因子值恰好为 $x$ 的物品个数，然后从小到大枚举 $x\in [1,M]$，将 $2x,3x,\dots $ 的频次累加到 $freq[x]$ 中：

$$freq[x]\leftarrow \sum\limits_{k=1}^{\lfloor M/x\rfloor} freq[kx].$$

由于枚举倍数时只读取下标严格大于 $x$ 的项（$kx\ge 2x>x$），而这些项尚未被修改，因此可以直接在 $freq$ 数组上原地累加。除去物品 $i$ 自身后，就有 $c_i=freq[factor_i]-1$。根据调和级数性质，这一步的时间复杂度仅为 $O(M\log M)$。

**第二步：按价格排序与贪心选择**

设所有物品的最低单价为 $mn=min_iprice_i$。对于每次只得 $1$ 份的普通购买，显然只需购买单价为 $mn$ 的物品，凑齐 $2$ 份的花费为 $2\cdot mn$。

对于物品 $i$ 的 $c_i$ 次“买一送一”配额（每次花费 $price_i$ 获得 $2$ 份）：

- 若 $price_i>2\cdot mn$，则花 $price_i$ 得 $2$ 份不如直接花 $2\cdot mn$ 买 $2$ 份最便宜的物品划算，可以直接舍弃；
- 若 $price_i\le 2\cdot mn$，则“买一送一”不劣于单买最便宜的物品，应当按 $price_i$ 从小到大优先购买。

当所有满足 $price_i\le 2\cdot mn$ 的“买一送一”配额买完（或预算不足以购买下一个“买一送一”）后，将剩余预算全部用于购买单价为 $mn$ 的物品即可。

为什么不会出现“放弃最后一次价格为 $p\le 2\cdot mn$ 的买一送一（减少 $2$ 份），改买多份单价为 $mn$ 的物品反而获得 $3$ 份”的情况？因为 $mn$ 是全局最低单价，所有物品均满足 $p\ge mn$。若当前剩余预算 $r<mn$（无法再多买 $1$ 份 $mn$），即使退掉一次花费为 $p\le 2\cdot mn$ 的“买一送一”，预算变为 $r+p<mn+2\cdot mn=3\cdot mn$，最多也只能买 $2$ 份单价为 $mn$ 的物品，总数量不可能增加。因此该贪心策略严格最优。

实现时，只需将 $items$ 按价格升序排序，排序后 $mn=items[0][1]$，顺序遍历满足 $price_i\le 2\cdot mn$ 的物品贪心购买即可。

**代码**

```C++
class Solution {
public:
    int maximumSaleItems(vector<vector<int>>& items, int budget) {
        sort(items.begin(), items.end(), [](const auto& a, const auto& b) {
            return a[1] < b[1];
        });
        int mx = 0;
        for (const auto& item : items) {
            mx = max(mx, item[0]);
        }
        vector<int> freq(mx + 1, 0);
        for (const auto& item : items) {
            freq[item[0]]++;
        }
        for (int i = 1; i <= mx; i++) {
            if (freq[i] > 0) {
                for (int j = i * 2; j <= mx; j += i) {
                    freq[i] += freq[j];
                }
            }
        }

        int mn = items[0][1];
        int ans = 0;
        for (const auto& item : items) {
            int factor = item[0], price = item[1];
            if (price - mn > mn) {
                break;
            }
            int cnt = freq[factor] - 1;
            int take = min(cnt, budget / price);
            ans += take * 2;
            budget -= take * price;
        }
        ans += budget / mn;
        return ans;
    }
};
```

```Java
class Solution {
    public int maximumSaleItems(int[][] items, int budget) {
        Arrays.sort(items, (a, b) -> Integer.compare(a[1], b[1]));
        int mx = 0;
        for (int[] item : items) {
            mx = Math.max(mx, item[0]);
        }
        int[] freq = new int[mx + 1];
        for (int[] item : items) {
            freq[item[0]]++;
        }
        for (int i = 1; i <= mx; i++) {
            if (freq[i] > 0) {
                for (int j = i * 2; j <= mx; j += i) {
                    freq[i] += freq[j];
                }
            }
        }

        int mn = items[0][1];
        int ans = 0;
        for (int[] item : items) {
            int factor = item[0], price = item[1];
            if (price - mn > mn) {
                break;
            }
            int cnt = freq[factor] - 1;
            int take = Math.min(cnt, budget / price);
            ans += take * 2;
            budget -= take * price;
        }
        ans += budget / mn;
        return ans;
    }
}
```

```Python
class Solution:
    def maximumSaleItems(self, items: List[List[int]], budget: int) -> int:
        items.sort(key=lambda x: x[1])
        mx = max(factor for factor, _ in items)
        freq = [0] * (mx + 1)
        for factor, _ in items:
            freq[factor] += 1
        for i in range(1, mx + 1):
            if freq[i] > 0:
                for j in range(i * 2, mx + 1, i):
                    freq[i] += freq[j]

        mn = items[0][1]
        ans = 0
        for factor, price in items:
            if price > mn * 2:
                break
            cnt = freq[factor] - 1
            take = min(cnt, budget // price)
            ans += take * 2
            budget -= take * price
        ans += budget // mn
        return ans
```

```Go
func maximumSaleItems(items [][]int, budget int) int {
    slices.SortFunc(items, func(a, b []int) int {
        return a[1] - b[1]
    })
    mx := 0
    for _, item := range items {
        mx = max(mx, item[0])
    }
    freq := make([]int, mx+1)
    for _, item := range items {
        freq[item[0]]++
    }
    for i := 1; i <= mx; i++ {
        if freq[i] > 0 {
            for j := i * 2; j <= mx; j += i {
                freq[i] += freq[j]
            }
        }
    }

    mn := items[0][1]
    ans := 0
    for _, item := range items {
        factor, price := item[0], item[1]
        if price > mn*2 {
            break
        }
        cnt := freq[factor] - 1
        take := min(cnt, budget/price)
        ans += take * 2
        budget -= take * price
    }
    ans += budget / mn
    return ans
}
```

```CSharp
public class Solution {
    public int MaximumSaleItems(int[][] items, int budget) {
        Array.Sort(items, (a, b) => a[1].CompareTo(b[1]));
        int mx = 0;
        foreach (var item in items) {
            mx = Math.Max(mx, item[0]);
        }
        int[] freq = new int[mx + 1];
        foreach (var item in items) {
            freq[item[0]]++;
        }
        for (int i = 1; i <= mx; i++) {
            if (freq[i] > 0) {
                for (int j = i * 2; j <= mx; j += i) {
                    freq[i] += freq[j];
                }
            }
        }

        int mn = items[0][1];
        int ans = 0;
        foreach (var item in items) {
            int factor = item[0], price = item[1];
            if (price - mn > mn) {
                break;
            }
            int cnt = freq[factor] - 1;
            int take = Math.Min(cnt, budget / price);
            ans += take * 2;
            budget -= take * price;
        }
        ans += budget / mn;
        return ans;
    }
}
```

```C
int cmp(const void* a, const void* b) {
    const int* itemA = *(const int**)a;
    const int* itemB = *(const int**)b;
    return (itemA[1] > itemB[1]) - (itemA[1] < itemB[1]);
}

int maximumSaleItems(int** items, int itemsSize, int* itemsColSize, int budget) {
    qsort(items, itemsSize, sizeof(int*), cmp);
    int mx = 0;
    for (int i = 0; i < itemsSize; i++) {
        if (items[i][0] > mx) {
            mx = items[i][0];
        }
    }
    int* freq = (int*)calloc(mx + 1, sizeof(int));
    for (int i = 0; i < itemsSize; i++) {
        freq[items[i][0]]++;
    }
    for (int i = 1; i <= mx; i++) {
        if (freq[i] > 0) {
            for (int j = i * 2; j <= mx; j += i) {
                freq[i] += freq[j];
            }
        }
    }

    int mn = items[0][1];
    int ans = 0;
    for (int i = 0; i < itemsSize; i++) {
        int factor = items[i][0], price = items[i][1];
        if (price - mn > mn) {
            break;
        }
        int cnt = freq[factor] - 1;
        int take = budget / price;
        if (cnt < take) {
            take = cnt;
        }
        ans += take * 2;
        budget -= take * price;
    }
    ans += budget / mn;
    free(freq);
    return ans;
}
```

```JavaScript
var maximumSaleItems = function(items, budget) {
    items.sort((a, b) => a[1] - b[1]);
    let mx = 0;
    for (const [factor] of items) {
        mx = Math.max(mx, factor);
    }
    const freq = new Int32Array(mx + 1);
    for (const [factor] of items) {
        freq[factor]++;
    }
    for (let i = 1; i <= mx; i++) {
        if (freq[i] > 0) {
            for (let j = i * 2; j <= mx; j += i) {
                freq[i] += freq[j];
            }
        }
    }

    const mn = items[0][1];
    let ans = 0;
    for (const [factor, price] of items) {
        if (price > mn * 2) {
            break;
        }
        const cnt = freq[factor] - 1;
        const take = Math.min(cnt, Math.floor(budget / price));
        ans += take * 2;
        budget -= take * price;
    }
    ans += Math.floor(budget / mn);
    return ans;
};
```

```TypeScript
function maximumSaleItems(items: number[][], budget: number): number {
    items.sort((a, b) => a[1] - b[1]);
    let mx = 0;
    for (const [factor] of items) {
        mx = Math.max(mx, factor);
    }
    const freq = new Int32Array(mx + 1);
    for (const [factor] of items) {
        freq[factor]++;
    }
    for (let i = 1; i <= mx; i++) {
        if (freq[i] > 0) {
            for (let j = i * 2; j <= mx; j += i) {
                freq[i] += freq[j];
            }
        }
    }

    const mn = items[0][1];
    let ans = 0;
    for (const [factor, price] of items) {
        if (price > mn * 2) {
            break;
        }
        const cnt = freq[factor] - 1;
        const take = Math.min(cnt, Math.floor(budget / price));
        ans += take * 2;
        budget -= take * price;
    }
    ans += Math.floor(budget / mn);
    return ans;
}
```

```Rust
impl Solution {
    pub fn maximum_sale_items(mut items: Vec<Vec<i32>>, mut budget: i32) -> i32 {
        items.sort_unstable_by_key(|item| item[1]);
        let mx = items.iter().map(|item| item[0] as usize).max().unwrap_or(0);
        let mut freq = vec![0i32; mx + 1];
        for item in &items {
            freq[item[0] as usize] += 1;
        }
        for i in 1..=mx {
            if freq[i] > 0 {
                for j in (i * 2..=mx).step_by(i) {
                    freq[i] += freq[j];
                }
            }
        }

        let mn = items[0][1];
        let mut ans = 0;
        for item in &items {
            let (factor, price) = (item[0] as usize, item[1]);
            if price - mn > mn {
                break;
            }
            let cnt = freq[factor] - 1;
            let take = cnt.min(budget / price);
            ans += take * 2;
            budget -= take * price;
        }
        ans += budget / mn;
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\log n+M\log M)$，其中 $n$ 是数组 $items$ 的长度，$M=max_i factor_i\le n$ 是最大因子值。对数组按价格排序需要 $O(n\log n)$ 的时间，按调和级数枚举倍数需要 $O(M\log M)$ 的时间，最后贪心遍历需要 $O(n)$ 的时间。
- 空间复杂度：$O(M+\log n)$。频次数组 $freq$ 需要 $O(M)$ 的空间，排序需要 $O(\log n)$ 的栈空间。
