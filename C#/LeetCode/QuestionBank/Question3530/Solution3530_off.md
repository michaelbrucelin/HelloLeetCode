### [有向无环图中合法拓扑排序的最大利润](https://leetcode.cn/problems/maximum-profit-from-valid-topological-order-in-dag/solutions/4068356/you-xiang-wu-huan-tu-zhong-he-fa-tuo-bu-rmbmw/)

#### 方法一：状态压缩动态规划

**思路与算法**

假设已经处理了集合 $S$ 中的所有节点。对于一个尚未处理的节点 $v$，只要所有指向 $v$ 的边的起点都在 $S$ 中，就可以将 $v$ 放在拓扑排序的第 $\vert S\vert +1$ 个位置。

因此，即使前面处理节点的顺序不同，只要已处理的节点集合相同，后续可选的节点及其位置就完全相同。对于同一个集合 $S$，我们只需保留利润最大的处理顺序。

设 $f[S]$ 表示恰好处理完集合 $S$ 中的节点时，可以获得的最大利润。初始时，尚未处理任何节点，因此 $f[\varnothing ]=0$。由于每个节点的得分均为正数，其余状态可以初始化为 $-1$，表示当前不可达。

记 $pre[v]$ 为所有满足 $u\rightarrow v$ 的节点 $u$ 组成的集合。对于每个可达的状态 $S$，枚举满足 $v\notin S$ 且 $pre[v]\subseteq S$ 的节点 $v$。处理节点 $v$ 可以获得 $(\vert S\vert +1)\times score[v]$ 的利润，因此有如下转移：

$$f[S\cup {v}]=max(f[S\cup {v}],f[S]+(\vert S\vert +1)\times score[v]).$$

由于 $n\le 22$，我们可以用一个 $n$ 位二进制数表示集合 $S$，其中从低到高的第 $i$ 位为 $1$ 表示节点 $i$ 在集合中。每次转移都会将一个二进制位从 $0$ 变为 $1$，因此按二进制数从小到大的顺序枚举状态即可。最终，所有节点均已处理，答案为 $f[2^n-1]$。

**代码**

```C++
class Solution {
public:
    int maxProfit(int n, vector<vector<int>>& edges, vector<int>& score) {
        vector<int> pre(n);
        for (const auto& e : edges) {
            pre[e[1]] |= 1 << e[0];
        }

        vector<int> f(1 << n, -1);
        f[0] = 0;
        for (int s = 0; s < (1 << n); ++s) {
            if (f[s] == -1) {
                continue;
            }
            int pos = __builtin_popcount(s) + 1;
            for (int v = 0; v < n; ++v) {
                if ((s >> v & 1) || (s & pre[v]) != pre[v]) {
                    continue;
                }
                int t = s | (1 << v);
                f[t] = max(f[t], f[s] + pos * score[v]);
            }
        }
        return f.back();
    }
};
```

```Python
class Solution:
    def maxProfit(self, n: int, edges: List[List[int]], score: List[int]) -> int:
        pre = [0] * n
        for u, v in edges:
            pre[v] |= 1 << u

        nodes = [(1 << v, pre[v], score[v]) for v in range(n)]
        f = [-1] * (1 << n)
        f[0] = 0
        for s, profit in enumerate(f):
            if profit == -1:
                continue
            pos = s.bit_count() + 1
            for bit, need, val in nodes:
                if s & bit or s & need != need:
                    continue
                t = s | bit
                candidate = profit + pos * val
                if candidate > f[t]:
                    f[t] = candidate
        return f[-1]
```

```Java
class Solution {
    public int maxProfit(int n, int[][] edges, int[] score) {
        int[] pre = new int[n];
        for (int[] e : edges) {
            pre[e[1]] |= 1 << e[0];
        }

        int[] f = new int[1 << n];
        java.util.Arrays.fill(f, -1);
        f[0] = 0;
        for (int s = 0; s < (1 << n); ++s) {
            if (f[s] == -1) {
                continue;
            }
            int pos = Integer.bitCount(s) + 1;
            for (int v = 0; v < n; ++v) {
                if (((s >> v) & 1) == 1 || (s & pre[v]) != pre[v]) {
                    continue;
                }
                int t = s | (1 << v);
                f[t] = Math.max(f[t], f[s] + pos * score[v]);
            }
        }
        return f[(1 << n) - 1];
    }
}
```

```CSharp
public class Solution {
    public int MaxProfit(int n, int[][] edges, int[] score) {
        int[] pre = new int[n];
        foreach (var e in edges) {
            pre[e[1]] |= 1 << e[0];
        }

        int[] f = new int[1 << n];
        System.Array.Fill(f, -1);
        f[0] = 0;
        for (int s = 0; s < (1 << n); ++s) {
            if (f[s] == -1) {
                continue;
            }
            int pos = System.Numerics.BitOperations.PopCount((uint)s) + 1;
            for (int v = 0; v < n; ++v) {
                if (((s >> v) & 1) == 1 || (s & pre[v]) != pre[v]) {
                    continue;
                }
                int t = s | (1 << v);
                f[t] = System.Math.Max(f[t], f[s] + pos * score[v]);
            }
        }
        return f[(1 << n) - 1];
    }
}
```

```Go
func maxProfit(n int, edges [][]int, score []int) int {
    pre := make([]int, n)
    for _, e := range edges {
        pre[e[1]] |= 1 << e[0]
    }

    f := make([]int, 1<<n)
    for i := range f {
        f[i] = -1
    }
    f[0] = 0
    for s := 0; s < (1 << n); s++ {
        if f[s] == -1 {
            continue
        }
        pos := bits.OnesCount(uint(s)) + 1
        for v := 0; v < n; v++ {
            if ((s>>v)&1) == 1 || (s&pre[v]) != pre[v] {
                continue
            }
            t := s | (1 << v)
            if f[s]+pos*score[v] > f[t] {
                f[t] = f[s] + pos*score[v]
            }
        }
    }
    return f[(1<<n)-1]
}
```

```C
int maxProfit(int n, int** edges, int edgesSize, int* edgesColSize, int* score, int scoreSize) {
    int* pre = (int*)calloc(n, sizeof(int));
    for (int i = 0; i < edgesSize; i++) {
        pre[edges[i][1]] |= 1 << edges[i][0];
    }

    int total = 1 << n;
    int* f = (int*)malloc(total * sizeof(int));
    for (int i = 0; i < total; i++) f[i] = -1;
    f[0] = 0;

    for (int s = 0; s < total; s++) {
        if (f[s] == -1) {
            continue;
        }
        int pos = __builtin_popcount((unsigned)s) + 1;
        for (int v = 0; v < n; v++) {
            if (((s >> v) & 1) == 1 || (s & pre[v]) != pre[v]) {
                continue;
            }
            int t = s | (1 << v);
            int val = f[s] + pos * score[v];
            if (val > f[t]) f[t] = val;
        }
    }

    int ans = f[total - 1];
    free(pre);
    free(f);
    return ans;
}
```

```JavaScript
var maxProfit = function(n, edges, score) {
    const pre = new Array(n).fill(0);
    for (const e of edges) {
        pre[e[1]] |= 1 << e[0];
    }

    const total = 1 << n;
    const f = new Array(total).fill(-1);
    f[0] = 0;

    for (let s = 0; s < total; s++) {
        if (f[s] === -1) {
            continue;
        }
        let pos = popcount(s) + 1;
        for (let v = 0; v < n; v++) {
            if (((s >> v) & 1) === 1 || (s & pre[v]) !== pre[v]) {
                continue;
            }
            const t = s | (1 << v);
            f[t] = Math.max(f[t], f[s] + pos * score[v]);
        }
    }
    return f[total - 1];
};

function popcount(x) {
    let c = 0;
    while (x) {
        x &= x - 1;
        c++;
    }
    return c;
}
```

```TypeScript
function maxProfit(n: number, edges: number[][], score: number[]): number {
    const pre: number[] = new Array(n).fill(0);
    for (const e of edges) {
        pre[e[1]] |= 1 << e[0];
    }

    const total = 1 << n;
    const f: number[] = new Array(total).fill(-1);
    f[0] = 0;

    for (let s = 0; s < total; s++) {
        if (f[s] === -1) {
            continue;
        }
        const pos = popcount(s) + 1;
        for (let v = 0; v < n; v++) {
            if (((s >> v) & 1) === 1 || (s & pre[v]) !== pre[v]) {
                continue;
            }
            const t = s | (1 << v);
            f[t] = Math.max(f[t], f[s] + pos * score[v]);
        }
    }
    return f[total - 1];
}

function popcount(x: number): number {
    let c = 0;
    while (x) {
        x &= x - 1;
        c++;
    }
    return c;
}
```

```Rust
impl Solution {
    pub fn max_profit(n: i32, edges: Vec<Vec<i32>>, score: Vec<i32>) -> i32 {
        let n = n as usize;
        let mut pre: Vec<usize> = vec![0; n];
        for e in &edges {
            pre[e[1] as usize] |= 1 << e[0];
        }

        let total = 1usize << n;
        let mut f: Vec<i32> = vec![-1; total];
        f[0] = 0;

        for s in 0..total {
            if f[s] == -1 {
                continue;
            }
            let pos = (s.count_ones() as i32) + 1;
            for v in 0..n {
                if ((s >> v) & 1) == 1 || (s & pre[v]) != pre[v] {
                    continue;
                }
                let t = s | (1 << v);
                let val = f[s] + pos * score[v];
                if val > f[t] {
                    f[t] = val;
                }
            }
        }
        f[total - 1]
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\times 2^n)$，其中 $n$ 为节点个数。预处理所有节点的前驱集合需要 $O(n^2)$ 的时间，共有 $2^n$ 个状态，每个状态至多枚举 $n$ 个节点。
- 空间复杂度：$O(2^n)$。动态规划数组 $f$ 需要 $O(2^n)$ 的空间，前驱集合数组 $pre$ 需要 $O(n)$ 的空间。
