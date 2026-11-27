### [购买最多物品数目 I](https://leetcode.cn/problems/maximum-number-of-items-from-sale-i/solutions/4059756/gou-mai-zui-duo-wu-pin-shu-mu-i-by-leetc-zl9w/)

#### 方法一：动态规划（0-1 背包）

**思路与算法**

根据题意，对于每种物品 $i$：

- 当我们购买**第 $1$ 份**物品 $i$ 时，除了获得物品 $i$ 本身（$1$ 份）以外，还会免费获得所有满足 $j\ne i$ 且 $factor_i\vert factor_j$ 的物品 $j$ 各 $1$ 份。由于当 $j=i$ 时必然满足 $factor_i\vert factor_i$，因此购买第 $1$ 份物品 $i$ 所获得的总物品数（自身加上免费物品），恰好等于数组中满足 $factor_i\vert factor_j$ 的下标 $j$（包含 $j=i$）的总数，记为 $cnt_i$。
- 当我们购买**第 $2$ 份及更多份**物品 $i$ 时，不再触发任何免费赠送，每花费 $price_i$ 只能获得 $1$ 份物品。

因此，任意一种购买方案都可以拆分为两个阶段：

1. **首次购买阶段**：从 $n$ 种物品中选出若干种，每种各购买 $1$ 份。其中选择物品 $i$ 的花费为 $price_i$，获得的物品数为 $cnt_i$。这对应经典的 **0-1 背包问题**。
2. **追加购买阶段**：由于追加购买任意物品都只能每份获得 $1$ 件物品，为了让追加购买的数量最多，应当将剩余预算全部用于购买全局单价最低的物品。设所有物品的最低单价为 $mn=min_{0\le i<n} price_i$。

我们可以定义动态规划数组 $f[j]$，表示在首次购买阶段花费不超过 $j$ 时能够获得的最大物品数。初始时 $f[0\dots budget]=0$。遍历每种物品 $i$，统计满足 $factor_i\vert factor_j$ 的下标数量 $cnt_i$，并按 $0-1$ 背包的方式倒序更新状态：

$$f[j]=max(f[j],f[j-price_i]+cnt_i),price_i\le j\le budget.$$

状态转移完成后，枚举首次购买阶段的花费 $j\in [0,budget]$，剩余预算 $budget-j$ 全部用来购买单价为 $mn$ 的物品，可额外获得 $\bigg\lfloor\dfrac{budget-j}{mn}\bigg\rfloor$ 份物品。最终答案即为：

$$0\le j\le budgetmax(f[j]+\bigg\lfloor\dfrac{budget-j}{mn}\bigg\rfloor).$$

**代码**

```C++
class Solution {
public:
    int maximumSaleItems(vector<vector<int>>& items, int budget) {
        vector<int> f(budget + 1, 0);
        int mn = INT_MAX;
        for (const auto& item : items) {
            int factor = item[0], price = item[1];
            mn = min(mn, price);
            int cnt = 0;
            for (const auto& other : items) {
                if (other[0] % factor == 0) {
                    cnt++;
                }
            }
            for (int j = budget; j >= price; j--) {
                f[j] = max(f[j], f[j - price] + cnt);
            }
        }
        int ans = 0;
        for (int j = 0; j <= budget; j++) {
            ans = max(ans, f[j] + (budget - j) / mn);
        }
        return ans;
    }
};
```

```Java
class Solution {
    public int maximumSaleItems(int[][] items, int budget) {
        int[] f = new int[budget + 1];
        int mn = Integer.MAX_VALUE;
        for (int[] item : items) {
            int factor = item[0], price = item[1];
            mn = Math.min(mn, price);
            int cnt = 0;
            for (int[] other : items) {
                if (other[0] % factor == 0) {
                    cnt++;
                }
            }
            for (int j = budget; j >= price; j--) {
                f[j] = Math.max(f[j], f[j - price] + cnt);
            }
        }
        int ans = 0;
        for (int j = 0; j <= budget; j++) {
            ans = Math.max(ans, f[j] + (budget - j) / mn);
        }
        return ans;
    }
}
```

```Python
class Solution:
    def maximumSaleItems(self, items: List[List[int]], budget: int) -> int:
        f = [0] * (budget + 1)
        mn = min(price for _, price in items)
        for factor, price in items:
            cnt = sum(1 for other_factor, _ in items if other_factor % factor == 0)
            for j in range(budget, price - 1, -1):
                if f[j - price] + cnt > f[j]:
                    f[j] = f[j - price] + cnt
        return max(f[j] + (budget - j) // mn for j in range(budget + 1))
```

```Go
func maximumSaleItems(items [][]int, budget int) int {
    f := make([]int, budget+1)
    mn := items[0][1]
    for _, item := range items {
        factor, price := item[0], item[1]
        mn = min(mn, price)
        cnt := 0
        for _, other := range items {
            if other[0]%factor == 0 {
                cnt++
            }
        }
        for j := budget; j >= price; j-- {
            f[j] = max(f[j], f[j-price]+cnt)
        }
    }
    ans := 0
    for j := 0; j <= budget; j++ {
        ans = max(ans, f[j]+(budget-j)/mn)
    }
    return ans
}
```

```CSharp
public class Solution {
    public int MaximumSaleItems(int[][] items, int budget) {
        int[] f = new int[budget + 1];
        int mn = int.MaxValue;
        foreach (var item in items) {
            int factor = item[0], price = item[1];
            mn = Math.Min(mn, price);
            int cnt = 0;
            foreach (var other in items) {
                if (other[0] % factor == 0) {
                    cnt++;
                }
            }
            for (int j = budget; j >= price; j--) {
                f[j] = Math.Max(f[j], f[j - price] + cnt);
            }
        }
        int ans = 0;
        for (int j = 0; j <= budget; j++) {
            ans = Math.Max(ans, f[j] + (budget - j) / mn);
        }
        return ans;
    }
}
```

```C
int maximumSaleItems(int** items, int itemsSize, int* itemsColSize, int budget) {
    int* f = (int*)calloc(budget + 1, sizeof(int));
    int mn = items[0][1];
    for (int i = 0; i < itemsSize; i++) {
        int factor = items[i][0], price = items[i][1];
        if (price < mn) {
            mn = price;
        }
        int cnt = 0;
        for (int k = 0; k < itemsSize; k++) {
            if (items[k][0] % factor == 0) {
                cnt++;
            }
        }
        for (int j = budget; j >= price; j--) {
            if (f[j - price] + cnt > f[j]) {
                f[j] = f[j - price] + cnt;
            }
        }
    }
    int ans = 0;
    for (int j = 0; j <= budget; j++) {
        int cur = f[j] + (budget - j) / mn;
        if (cur > ans) {
            ans = cur;
        }
    }
    free(f);
    return ans;
}
```

```JavaScript
var maximumSaleItems = function(items, budget) {
    const f = new Int32Array(budget + 1);
    let mn = Infinity;
    for (const [factor, price] of items) {
        mn = Math.min(mn, price);
        let cnt = 0;
        for (const [otherFactor] of items) {
            if (otherFactor % factor === 0) {
                cnt++;
            }
        }
        for (let j = budget; j >= price; j--) {
            f[j] = Math.max(f[j], f[j - price] + cnt);
        }
    }
    let ans = 0;
    for (let j = 0; j <= budget; j++) {
        ans = Math.max(ans, f[j] + Math.floor((budget - j) / mn));
    }
    return ans;
};
```

```TypeScript
function maximumSaleItems(items: number[][], budget: number): number {
    const f = new Int32Array(budget + 1);
    let mn = Infinity;
    for (const [factor, price] of items) {
        mn = Math.min(mn, price);
        let cnt = 0;
        for (const [otherFactor] of items) {
            if (otherFactor % factor === 0) {
                cnt++;
            }
        }
        for (let j = budget; j >= price; j--) {
            f[j] = Math.max(f[j], f[j - price] + cnt);
        }
    }
    let ans = 0;
    for (let j = 0; j <= budget; j++) {
        ans = Math.max(ans, f[j] + Math.floor((budget - j) / mn));
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn maximum_sale_items(items: Vec<Vec<i32>>, budget: i32) -> i32 {
        let budget_usize = budget as usize;
        let mut f = vec![0; budget_usize + 1];
        let mut mn = i32::MAX;
        for item in &items {
            let (factor, price) = (item[0], item[1]);
            mn = mn.min(price);
            let cnt = items.iter().filter(|other| other[0] % factor == 0).count() as i32;
            let price_usize = price as usize;
            for j in (price_usize..=budget_usize).rev() {
                f[j] = f[j].max(f[j - price_usize] + cnt);
            }
        }
        (0..=budget_usize)
            .map(|j| f[j] + (budget - j as i32) / mn)
            .max()
            .unwrap_or(0)
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n^2+n\cdot budget)$，其中 $n$ 是数组 $items$ 的长度。对每种物品统计满足整除关系的物品数量需要 $O(n)$ 的时间，进行 $0-1$ 背包状态转移需要 $O(budget)$ 的时间。
- 空间复杂度：$O(budget)$。即为动态规划数组 $f$ 的空间开销。
