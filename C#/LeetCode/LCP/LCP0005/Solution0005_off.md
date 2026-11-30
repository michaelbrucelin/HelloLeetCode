### [发 LeetCoin](https://leetcode.cn/problems/coin-bonus/solutions/2477616/fa-leetcoin-by-leetcode-solution-i2zm/?envType=problem-list-v2&envId=04xjKEs9)

#### 题目分析

问题可以抽象成这样一个模型：给定一棵树，进行如下三种操作：

- `(1, u, k)` 给 $u$ 节点的值加上 $k$
- `(2, u, k)` 给 $u$ 节点子树上的所有节点的值加上 $k$
- `(3, u)` 查询 $u$ 节点子树的权值和

#### 方法一：DFS 序上建线段树

**思路**

将树上问题转化为线性问题是一个常用方法，而处理子树问题时，我们通常用 $DFS$ 序转化。我们可以先序遍历这棵树，得到 $DFS$ 序列。我们可以发现，在把树转化为 $DFS$ 序列之后同一棵子树上的点在这个序列中是连续的。这是解题的关键，也是树上问题转化为线性问题的经典套路之一。

![](./assets/img/Solution0005_off.gif)

接着这个问题就转化成了在一个线性序列中有三种操作：

- 单点修改：给某一个位置的元素加上 $k$
- 区间修改：给某一个区间的元素都加上 $k$
- 区间查询：查询某一个区间所有值的总和

于是我们就转化成了经典的线段树问题。在实现的时候，我们需要把 `leadership` 转化为邻接表。

代码如下。

**代码**

```C++
class Solution {
public:
    using LL = long long;

    static constexpr int MAX_N = 50000 + 5;
    static constexpr int P = int(1E9) + 7;

    vector <int> g[MAX_N];

    int sz[MAX_N], dfsOrder[MAX_N], id[MAX_N], p;

    int dfsGetOrder(int o) {
        dfsOrder[++p] = o;
        id[o] = p;
        for (const auto &x: g[o]) {
            sz[o] += dfsGetOrder(x);
        }
        return ++sz[o];
    }

    LL sum[MAX_N * 4], tag[MAX_N * 4];

    inline int ls(int o) {
        return o << 1;
    }

    inline int rs(int o) {
        return o << 1 | 1;
    }

    inline void pushUp(int o) {
        sum[o] = sum[ls(o)] + sum[rs(o)];
    }

    inline void pushDown(int o, int l, int r) {
        if (!tag[o]) return;
        int mid = (l + r) >> 1;
        tag[ls(o)] += tag[o]; tag[rs(o)] += tag[o];
        sum[ls(o)] += tag[o] * (mid - l + 1);
        sum[rs(o)] += tag[o] * (r - mid);
        tag[o] = 0;
    }

    void update(int o, int l, int r, int L, int R, int v) {
        if (L <= l && r <= R) {
            tag[o] += v;
            sum[o] += v * (r - l + 1);
            return;
        }
        int mid = (l + r) >> 1;
        pushDown(o, l, r);
        if (L <= mid) update(ls(o), l, mid, L, R, v);
        if (R > mid) update(rs(o), mid + 1, r, L, R, v);
        pushUp(o);
    }

    LL query(int o, int l, int r, int L, int R) {
        if (L <= l && r <= R) {
            return sum[o];
        }
        LL ret = 0;
        int mid = (l + r) >> 1;
        pushDown(o, l, r);
        if (L <= mid) ret += query(ls(o), l, mid, L, R);
        if (R > mid) ret += query(rs(o), mid + 1, r, L, R);
        return ret;
    }

    vector<int> bonus(int n, vector<vector<int>>& leadership, vector<vector<int>>& operations) {
        for (const auto &v: leadership) {
            g[v[0]].push_back(v[1]);
        }

        this->p = 0;
        fill(sz + 1, sz + n + 1, 0);
        dfsGetOrder(1);

        memset(sum, 0, sizeof sum);
        memset(tag, 0, sizeof tag);

        vector <int> ans;
        for (const auto &v: operations) {
            if (v[0] == 1) {
                update(1, 1, n, id[v[1]], id[v[1]], v[2]);
            } else if (v[0] == 2) {
                update(1, 1, n, id[v[1]], id[v[1]] + sz[v[1]] - 1, v[2]);
            } else {
                ans.push_back(query(1, 1, n, id[v[1]], id[v[1]] + sz[v[1]] - 1) % P);
            }
        }

        return ans;
    }
};
```

**复杂度**

- 时间复杂度：预处理（建立邻接表、求 $DFS$ 序等）的时间代价为 $O(n)$，这里三种操作中的每种操作的时间代价都是 $O(\log n)$，故渐进时间复杂度为 $O(n\log n)$。
- 空间复杂度：因为这是一棵树，所以邻接表的的总长度为 $2(n-1)$；线段树的 `sum` 数组和懒惰标记 `tag` 数组的长度这里开到 $4n$；预处理子树大小、DFS 序灯需要的空间代价为 $O(n)$；故渐进空间复杂度为 $O(n)$。
