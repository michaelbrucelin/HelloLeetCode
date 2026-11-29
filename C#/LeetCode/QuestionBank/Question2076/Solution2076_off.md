### [处理含限制条件的好友请求](https://leetcode.cn/problems/process-restricted-friend-requests/solutions/1101816/chu-li-han-x_ian-zhi-tiao-jian-de-hao-you-jj2q/)

#### 方法一：并查集

**思路与算法**

我们可以使用并查集维护朋友关系。

我们依次处理每一条好友请求。对于请求 $[x_i,y_i]$，记 $x_i$ 和 $y_i$ 在并查集中的代表元素为 $x$ 和 $y$，那么：

- 如果 $x=y$，那么它们 $x_i$ 和 $y_i$ 在之前已经是朋友了，这条好友请求也一定会成功；
- 如果 $x\ne y$，那么我们需要判断这条好友请求是否会违反规则，因此还需要枚举所有的限制。
    对于限制 $[u_j,v_j]$，记 $u_j$ 和 $v_j$ 在并查集中的代表元素为 $u$ 和 $v$。在当前好友请求前，一定有 $u\ne v$，并且我们希望如果当前好友请求成功，$u\ne v$ 仍然成立，所以我们不能将 **u 和 $v$ 所在的连通分量**合并起来。由于当前好友请求会合并 $x$ 和 $y$ 所在的连通分量，并且 $x,y,u,v$ 均为对应连通分量的代表元素，因此 $(x,y)=(u,v)$ 以及 $(y,x)=(v,u)$ 二者均不能成立，否则合并 $x$ 和 $y$ 所在的连通分量即为合并 $u$ 和 $v$ 所在的连通分量。
    如果所有的限制都满足，那么这条好友请求成功，否则失败。

对于每一条成功的好友请求，我们需要在并查集中将对应的连通分量进行合并。

**代码**

```C++
// 并查集模板
class UnionFind {
public:
    vector<int> parent;
    vector<int> size;
    int n;
    // 当前连通分量数目
    int setCount;

public:
    UnionFind(int _n): n(_n), setCount(_n), parent(_n), size(_n, 1) {
        iota(parent.begin(), parent.end(), 0);
    }

    int findset(int x) {
        return parent[x] == x ? x : parent[x] = findset(parent[x]);
    }

    bool unite(int x, int y) {
        x = findset(x);
        y = findset(y);
        if (x == y) {
            return false;
        }
        if (size[x] < size[y]) {
            swap(x, y);
        }
        parent[y] = x;
        size[x] += size[y];
        --setCount;
        return true;
    }

    bool connected(int x, int y) {
        x = findset(x);
        y = findset(y);
        return x == y;
    }
};

class Solution {
public:
    vector<bool> friendRequests(int n, vector<vector<int>>& restrictions, vector<vector<int>>& requests) {
        UnionFind uf(n);
        vector<bool> ans;
        for (const auto& req: requests) {
            int x = uf.findset(req[0]), y = uf.findset(req[1]);
            if (x != y) {
                bool check = true;
                for (const auto& res: restrictions) {
                    int u = uf.findset(res[0]), v = uf.findset(res[1]);
                    if ((x == u && y == v) || (x == v && y == u)) {
                        check = false;
                        break;
                    }
                }
                if (check) {
                    ans.push_back(true);
                    uf.unite(x, y);
                }
                else {
                    ans.push_back(false);
                }
            }
            else {
                ans.push_back(true);
            }
        }
        return ans;
    }
};
```

```Python
// 并查集模板
class UnionFind {
public:
    vector<int> parent;
    vector<int> size;
    int n;
    // 当前连通分量数目
    int setCount;

public:
    UnionFind(int _n): n(_n), setCount(_n), parent(_n), size(_n, 1) {
        iota(parent.begin(), parent.end(), 0);
    }

    int findset(int x) {
        return parent[x] == x ? x : parent[x] = findset(parent[x]);
    }

    bool unite(int x, int y) {
        x = findset(x);
        y = findset(y);
        if (x == y) {
            return false;
        }
        if (size[x] < size[y]) {
            swap(x, y);
        }
        parent[y] = x;
        size[x] += size[y];
        --setCount;
        return true;
    }

    bool connected(int x, int y) {
        x = findset(x);
        y = findset(y);
        return x == y;
    }
};

class Solution {
public:
    vector<bool> friendRequests(int n, vector<vector<int>>& restrictions, vector<vector<int>>& requests) {
        UnionFind uf(n);
        vector<bool> ans;
        for (const auto& req: requests) {
            int x = uf.findset(req[0]), y = uf.findset(req[1]);
            if (x != y) {
                bool check = true;
                for (const auto& res: restrictions) {
                    int u = uf.findset(res[0]), v = uf.findset(res[1]);
                    if ((x == u && y == v) || (x == v && y == u)) {
                        check = false;
                        break;
                    }
                }
                if (check) {
                    ans.push_back(true);
                    uf.unite(x, y);
                }
                else {
                    ans.push_back(false);
                }
            }
            else {
                ans.push_back(true);
            }
        }
        return ans;
    }
};
```

```Java
class Solution {
    public boolean[] friendRequests(int n, int[][] restrictions, int[][] requests) {
        UnionFind uf = new UnionFind(n);
        boolean[] ans = new boolean[requests.length];

        for (int i = 0; i < requests.length; i++) {
            int[] req = requests[i];
            int x = uf.findset(req[0]), y = uf.findset(req[1]);
            if (x != y) {
                boolean check = true;
                for (int[] res : restrictions) {
                    int u = uf.findset(res[0]), v = uf.findset(res[1]);
                    if ((x == u && y == v) || (x == v && y == u)) {
                        check = false;
                        break;
                    }
                }
                if (check) {
                    ans[i] = true;
                    uf.unite(x, y);
                } else {
                    ans[i] = false;
                }
            } else {
                ans[i] = true;
            }
        }
        return ans;
    }

    // 并查集模板
    class UnionFind {
        int[] parent;
        int[] size;
        int n;
        int setCount;

        public UnionFind(int _n) {
            n = _n;
            setCount = _n;
            parent = new int[n];
            size = new int[n];
            Arrays.fill(size, 1);
            for (int i = 0; i < n; i++) {
                parent[i] = i;
            }
        }

        public int findset(int x) {
            if (parent[x] != x) {
                parent[x] = findset(parent[x]);
            }
            return parent[x];
        }

        public boolean unite(int x, int y) {
            x = findset(x);
            y = findset(y);
            if (x == y) {
                return false;
            }
            if (size[x] < size[y]) {
                int temp = x;
                x = y;
                y = temp;
            }
            parent[y] = x;
            size[x] += size[y];
            setCount--;
            return true;
        }

        public boolean connected(int x, int y) {
            x = findset(x);
            y = findset(y);
            return x == y;
        }
    }
}
```

```CSharp
public class Solution {
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        UnionFind uf = new UnionFind(n);
        bool[] ans = new bool[requests.Length];

        for (int i = 0; i < requests.Length; i++) {
            int[] req = requests[i];
            int x = uf.Findset(req[0]), y = uf.Findset(req[1]);
            if (x != y) {
                bool check = true;
                foreach (int[] res in restrictions) {
                    int u = uf.Findset(res[0]), v = uf.Findset(res[1]);
                    if ((x == u && y == v) || (x == v && y == u)) {
                        check = false;
                        break;
                    }
                }
                if (check) {
                    ans[i] = true;
                    uf.Unite(x, y);
                } else {
                    ans[i] = false;
                }
            } else {
                ans[i] = true;
            }
        }
        return ans;
    }

    // 并查集模板
    public class UnionFind {
        private int[] parent;
        private int[] size;
        private int n;
        // 当前连通分量数目
        public int SetCount { get; private set; }

        public UnionFind(int _n) {
            n = _n;
            SetCount = _n;
            parent = new int[n];
            size = new int[n];
            for (int i = 0; i < n; i++) {
                parent[i] = i;
                size[i] = 1;
            }
        }

        public int Findset(int x) {
            if (parent[x] != x) {
                parent[x] = Findset(parent[x]);
            }
            return parent[x];
        }

        public bool Unite(int x, int y) {
            x = Findset(x);
            y = Findset(y);
            if (x == y) {
                return false;
            }
            if (size[x] < size[y]) {
                int temp = x;
                x = y;
                y = temp;
            }
            parent[y] = x;
            size[x] += size[y];
            SetCount--;
            return true;
        }

        public bool Connected(int x, int y) {
            x = Findset(x);
            y = Findset(y);
            return x == y;
        }
    }
}
```

```Go
// 并查集模板
type UnionFind struct {
    parent []int
    size   []int
    n      int
    // 当前连通分量数目
    setCount int
}

func NewUnionFind(n int) *UnionFind {
    parent := make([]int, n)
    size := make([]int, n)
    for i := 0; i < n; i++ {
        parent[i] = i
        size[i] = 1
    }
    return &UnionFind{
        parent:   parent,
        size:     size,
        n:        n,
        setCount: n,
    }
}

func (uf *UnionFind) Findset(x int) int {
    if uf.parent[x] != x {
        uf.parent[x] = uf.Findset(uf.parent[x])
    }
    return uf.parent[x]
}

func (uf *UnionFind) Unite(x, y int) bool {
    x = uf.Findset(x)
    y = uf.Findset(y)
    if x == y {
        return false
    }
    if uf.size[x] < uf.size[y] {
        x, y = y, x
    }
    uf.parent[y] = x
    uf.size[x] += uf.size[y]
    uf.setCount--
    return true
}

func (uf *UnionFind) Connected(x, y int) bool {
    x = uf.Findset(x)
    y = uf.Findset(y)
    return x == y
}

func friendRequests(n int, restrictions [][]int, requests [][]int) []bool {
    uf := NewUnionFind(n)
    ans := make([]bool, 0, len(requests))
    for _, req := range requests {
        x, y := uf.Findset(req[0]), uf.Findset(req[1])
        if x != y {
            check := true
            for _, res := range restrictions {
                u, v := uf.Findset(res[0]), uf.Findset(res[1])
                if (x == u && y == v) || (x == v && y == u) {
                    check = false
                    break
                }
            }
            if check {
                ans = append(ans, true)
                uf.Unite(x, y)
            } else {
                ans = append(ans, false)
            }
        } else {
            ans = append(ans, true)
        }
    }
    return ans
}
```

```C
// 并查集模板
typedef struct {
    int* parent;
    int* size;
    int n;
    // 当前连通分量数目
    int setCount;
} UnionFind;

UnionFind* createUnionFind(int n) {
    UnionFind* uf = (UnionFind*)malloc(sizeof(UnionFind));
    uf->n = n;
    uf->setCount = n;
    uf->parent = (int*)malloc(n * sizeof(int));
    uf->size = (int*)malloc(n * sizeof(int));
    for (int i = 0; i < n; i++) {
        uf->parent[i] = i;
        uf->size[i] = 1;
    }
    return uf;
}

int findset(UnionFind* uf, int x) {
    if (uf->parent[x] != x) {
        uf->parent[x] = findset(uf, uf->parent[x]);
    }
    return uf->parent[x];
}

bool unite(UnionFind* uf, int x, int y) {
    x = findset(uf, x);
    y = findset(uf, y);
    if (x == y) {
        return false;
    }
    if (uf->size[x] < uf->size[y]) {
        int temp = x;
        x = y;
        y = temp;
    }
    uf->parent[y] = x;
    uf->size[x] += uf->size[y];
    uf->setCount--;
    return true;
}

bool connected(UnionFind* uf, int x, int y) {
    x = findset(uf, x);
    y = findset(uf, y);
    return x == y;
}

void freeUnionFind(UnionFind* uf) {
    free(uf->parent);
    free(uf->size);
    free(uf);
}

bool* friendRequests(int n, int** restrictions, int restrictionsSize, int* restrictionsColSize,
                     int** requests, int requestsSize, int* requestsColSize, int* returnSize) {
    UnionFind* uf = createUnionFind(n);
    bool* ans = (bool*)malloc(requestsSize * sizeof(bool));
    *returnSize = 0;

    for (int i = 0; i < requestsSize; i++) {
        int x = findset(uf, requests[i][0]), y = findset(uf, requests[i][1]);
        if (x != y) {
            bool check = true;
            for (int j = 0; j < restrictionsSize; j++) {
                int u = findset(uf, restrictions[j][0]), v = findset(uf, restrictions[j][1]);
                if ((x == u && y == v) || (x == v && y == u)) {
                    check = false;
                    break;
                }
            }
            if (check) {
                ans[(*returnSize)++] = true;
                unite(uf, x, y);
            } else {
                ans[(*returnSize)++] = false;
            }
        } else {
            ans[(*returnSize)++] = true;
        }
    }

    freeUnionFind(uf);
    return ans;
}
```

```JavaScript
// 并查集模板
class UnionFind {
    constructor(n) {
        this.n = n;
        // 当前连通分量数目
        this.setCount = n;
        this.parent = Array.from({length: n}, (_, i) => i);
        this.size = new Array(n).fill(1);
    }

    findset(x) {
        if (this.parent[x] !== x) {
            this.parent[x] = this.findset(this.parent[x]);
        }
        return this.parent[x];
    }

    unite(x, y) {
        x = this.findset(x);
        y = this.findset(y);
        if (x === y) {
            return false;
        }
        if (this.size[x] < this.size[y]) {
            [x, y] = [y, x];
        }
        this.parent[y] = x;
        this.size[x] += this.size[y];
        this.setCount--;
        return true;
    }

    connected(x, y) {
        x = this.findset(x);
        y = this.findset(y);
        return x === y;
    }
}

var friendRequests = function(n, restrictions, requests) {
    const uf = new UnionFind(n);
    const ans = [];
    for (const req of requests) {
        const x = uf.findset(req[0]), y = uf.findset(req[1]);
        if (x !== y) {
            let check = true;
            for (const res of restrictions) {
                const u = uf.findset(res[0]), v = uf.findset(res[1]);
                if ((x === u && y === v) || (x === v && y === u)) {
                    check = false;
                    break;
                }
            }
            if (check) {
                ans.push(true);
                uf.unite(x, y);
            } else {
                ans.push(false);
            }
        } else {
            ans.push(true);
        }
    }
    return ans;
};
```

```TypeScript
// 并查集模板
class UnionFind {
    parent: number[];
    size: number[];
    n: number;
    // 当前连通分量数目
    setCount: number;

    constructor(n: number) {
        this.n = n;
        this.setCount = n;
        this.parent = Array.from({length: n}, (_, i) => i);
        this.size = new Array(n).fill(1);
    }

    findset(x: number): number {
        if (this.parent[x] !== x) {
            this.parent[x] = this.findset(this.parent[x]);
        }
        return this.parent[x];
    }

    unite(x: number, y: number): boolean {
        x = this.findset(x);
        y = this.findset(y);
        if (x === y) {
            return false;
        }
        if (this.size[x] < this.size[y]) {
            [x, y] = [y, x];
        }
        this.parent[y] = x;
        this.size[x] += this.size[y];
        this.setCount--;
        return true;
    }

    connected(x: number, y: number): boolean {
        x = this.findset(x);
        y = this.findset(y);
        return x === y;
    }
}

function friendRequests(n: number, restrictions: number[][], requests: number[][]): boolean[] {
    const uf = new UnionFind(n);
    const ans: boolean[] = [];
    for (const req of requests) {
        const x = uf.findset(req[0]), y = uf.findset(req[1]);
        if (x !== y) {
            let check = true;
            for (const res of restrictions) {
                const u = uf.findset(res[0]), v = uf.findset(res[1]);
                if ((x === u && y === v) || (x === v && y === u)) {
                    check = false;
                    break;
                }
            }
            if (check) {
                ans.push(true);
                uf.unite(x, y);
            } else {
                ans.push(false);
            }
        } else {
            ans.push(true);
        }
    }
    return ans;
};

```

```Rust
use std::collections::HashMap;

// 并查集模板
struct UnionFind {
    parent: Vec<usize>,
    size: Vec<usize>,
    n: usize,
    // 当前连通分量数目
    setCount: usize,
}

impl UnionFind {
    fn new(n: usize) -> Self {
        let mut parent = vec![0; n];
        for i in 0..n {
            parent[i] = i;
        }
        UnionFind {
            parent,
            size: vec![1; n],
            n,
            setCount: n,
        }
    }

    fn findset(&mut self, x: usize) -> usize {
        if self.parent[x] != x {
            self.parent[x] = self.findset(self.parent[x]);
        }
        self.parent[x]
    }

    fn unite(&mut self, x: usize, y: usize) -> bool {
        let mut x = self.findset(x);
        let mut y = self.findset(y);
        if x == y {
            return false;
        }
        if self.size[x] < self.size[y] {
            std::mem::swap(&mut x, &mut y);
        }
        self.parent[y] = x;
        self.size[x] += self.size[y];
        self.setCount -= 1;
        true
    }

    fn connected(&mut self, x: usize, y: usize) -> bool {
        let x = self.findset(x);
        let y = self.findset(y);
        x == y
    }
}

impl Solution {
    pub fn friend_requests(n: i32, restrictions: Vec<Vec<i32>>, requests: Vec<Vec<i32>>) -> Vec<bool> {
        let n = n as usize;
        let mut uf = UnionFind::new(n);
        let mut ans = Vec::new();

        for req in requests {
            let x = uf.findset(req[0] as usize);
            let y = uf.findset(req[1] as usize);
            if x != y {
                let mut check = true;
                for res in &restrictions {
                    let u = uf.findset(res[0] as usize);
                    let v = uf.findset(res[1] as usize);
                    if (x == u && y == v) || (x == v && y == u) {
                        check = false;
                        break;
                    }
                }
                if check {
                    ans.push(true);
                    uf.unite(x, y);
                } else {
                    ans.push(false);
                }
            } else {
                ans.push(true);
            }
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(mn\cdot \alpha (n))$，其中 $m$ 是数组 $restrictions$ 的长度，$\alpha (\cdot )$ 是反阿克曼函数，表示在路径压缩和按秩合并优化下的并查集的单次操作时间复杂度。
- 空间复杂度：$O(n)$，即为并查集需要使用的空间。
