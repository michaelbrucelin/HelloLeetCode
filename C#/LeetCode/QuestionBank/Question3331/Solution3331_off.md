### [修改后子树的大小](https://leetcode.cn/problems/find-subtree-sizes-after-changes/solutions/4055839/xiu-gai-hou-zi-shu-de-da-xiao-by-leetcod-akea/)

#### 方法一：深度优先搜索 + 哈希表

**思路与算法**

因为所有修改操作都是同时进行的，所以寻找新父节点时，需要以原树中的祖先关系为准。

我们从根节点开始进行深度优先搜索，用哈希表 $records$ 记录当前路径上的节点。其中，每个字符 $c$ 对应一个栈 $records[c]$。搜索到节点 $u$ 时，将它加入 $records[s[u]]$；完成对 $u$ 的搜索后，再将它移除。这样，每个栈中的节点都按深度递增的顺序排列。

我们用数组 $ans$ 统计子树大小，初始值均为 $0$。搜索到节点 $u$ 时，将 $ans[u]$ 增加 $1$，表示节点 $u$ 本身。对于它的每个子节点 $v$，先递归搜索，再确定新父节点 $u_{new}$。此时，$v$ 及其后代都已经出栈，栈中只剩下 $v$ 在原树中的祖先：

- 如果 $records[s[v]]$ 非空，那么栈顶节点就是距离 $v$ 最近的同字符祖先，即为 $u_{new}$；
- 否则，$v$ 的父节点不变，即 $u_{new}=u$。

因为每个节点的新父节点都是它在原树中的祖先，所以修改后以 $v$ 为根的子树，一定包含在原来的子树中。完成对 $v$ 的搜索时，它在新树中的所有子节点都已处理完毕，并将各自的子树大小累加到 $ans[v]$ 中。因此，$ans[v]$ 就是最终的子树大小，将它累加到 $ans[u_{new}]$ 中即可。

**细节**

由于 $s$ 只包含小写英文字母，因此可以用长度为 $26$ 的数组代替哈希表。

**代码**

```C++
class Solution {
public:
    vector<int> findSubtreeSizes(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> g_old(n);
        for (int i = 1; i < n; ++i) {
            g_old[parent[i]].push_back(i);
        }

        vector<vector<int>> records(26);
        vector<int> ans(n);
        function<void(int)> operate = [&](int u) {
            ++ans[u];
            records[s[u] - 'a'].push_back(u);
            for (int v: g_old[u]) {
                operate(v);
                int u_new = records[s[v] - 'a'].empty() ? u : records[s[v] - 'a'].back();
                ans[u_new] += ans[v];
            }
            records[s[u] - 'a'].pop_back();
        };

        operate(0);
        return ans;
    }
};
```

```Python
class Solution:
    def findSubtreeSizes(self, parent: List[int], s: str) -> List[int]:
        n = len(parent)

        g_old = defaultdict(list)
        for i in range(1, n):
            g_old[parent[i]].append(i)

        records = defaultdict(list)
        ans = [0] * n
        def operate(u: int):
            ans[u] += 1
            records[s[u]].append(u)
            for v in g_old[u]:
                operate(v)
                u_new = records[s[v]][-1] if records[s[v]] else u
                ans[u_new] += ans[v]
            records[s[u]].pop()

        operate(0)
        return ans
```

```Java
class Solution {
    private Map<Integer, List<Integer>> gOld;
    private Map<Character, List<Integer>> records;
    private int[] ans;
    private String s;

    public int[] findSubtreeSizes(int[] parent, String s) {
        int n = parent.length;
        this.s = s;

        this.gOld = new HashMap<>();
        for (int i = 1; i < n; i++) {
            gOld.computeIfAbsent(parent[i], k -> new ArrayList<>()).add(i);
        }

        this.records = new HashMap<>();
        this.ans = new int[n];

        operate(0);
        return ans;
    }

    private void operate(int u) {
        ans[u] += 1;
        records.computeIfAbsent(s.charAt(u), k -> new ArrayList<>()).add(u);
        for (int v : gOld.getOrDefault(u, Collections.emptyList())) {
            operate(v);
            List<Integer> rec = records.getOrDefault(s.charAt(v), Collections.emptyList());
            int uNew = rec.isEmpty() ? u : rec.get(rec.size() - 1);
            ans[uNew] += ans[v];
        }
        List<Integer> r = records.get(s.charAt(u));
        r.remove(r.size() - 1);
    }
}
```

```CSharp
public class Solution {
    public int[] FindSubtreeSizes(int[] parent, string s) {
        int n = parent.Length;

        var gOld = new Dictionary<int, List<int>>();
        for (int i = 1; i < n; i++) {
            if (!gOld.TryGetValue(parent[i], out var list)) {
                list = new List<int>();
                gOld[parent[i]] = list;
            }
            list.Add(i);
        }

        var records = new Dictionary<char, List<int>>();
        var ans = new int[n];

        void Operate(int u) {
            ans[u] += 1;
            if (!records.TryGetValue(s[u], out var ru)) {
                ru = new List<int>();
                records[s[u]] = ru;
            }
            ru.Add(u);

            if (gOld.TryGetValue(u, out var children)) {
                foreach (int v in children) {
                    Operate(v);
                    var rec = records.TryGetValue(s[v], out var rv) ? rv : null;
                    int uNew = (rec == null || rec.Count == 0) ? u : rec[rec.Count - 1];
                    ans[uNew] += ans[v];
                }
            }

            var r = records[s[u]];
            r.RemoveAt(r.Count - 1);
        }

        Operate(0);
        return ans;
    }
}
```

```Go
func findSubtreeSizes(parent []int, s string) []int {
    n := len(parent)

    gOld := make(map[int][]int)
    for i := 1; i < n; i++ {
        gOld[parent[i]] = append(gOld[parent[i]], i)
    }

    records := make(map[byte][]int)
    ans := make([]int, n)

    var operate func(int)
    operate = func(u int) {
        ans[u]++
        c := s[u]
        records[c] = append(records[c], u)
        for _, v := range gOld[u] {
            operate(v)
            rec := records[s[v]]
            var uNew int
            if len(rec) == 0 {
                uNew = u
            } else {
                uNew = rec[len(rec)-1]
            }
            ans[uNew] += ans[v]
        }
        records[c] = records[c][:len(records[c])-1]
    }

    operate(0)
    return ans
}
```

```C
typedef struct {
    int *data;
    int size;
    int cap;
} IntVector;

static void iv_init(IntVector *v) {
    v->data = NULL;
    v->size = 0;
    v->cap = 0;
}

static void iv_push(IntVector *v, int x) {
    if (v->size == v->cap) {
        v->cap = v->cap ? v->cap * 2 : 4;
        v->data = realloc(v->data, sizeof(int) * v->cap);
    }
    v->data[v->size++] = x;
}

static void iv_pop(IntVector *v) {
    if (v->size > 0) v->size--;
}

static int iv_back(const IntVector *v) {
    return v->data[v->size - 1];
}

static void iv_free(IntVector *v) {
    free(v->data);
    v->data = NULL;
    v->size = v->cap = 0;
}

static void operate(int u,
                    IntVector *g_old,
                    IntVector *records,
                    int *ans,
                    const char *s) {
    ans[u] += 1;
    int c = s[u] - 'a';
    iv_push(&records[c], u);

    IntVector *children = &g_old[u];
    for (int i = 0; i < children->size; i++) {
        int v = children->data[i];
        operate(v, g_old, records, ans, s);

        int cv = s[v] - 'a';
        int u_new = (records[cv].size > 0) ? iv_back(&records[cv]) : u;
        ans[u_new] += ans[v];
    }

    iv_pop(&records[c]);
}

int* findSubtreeSizes(int* parent, int parentSize, char* s, int* returnSize) {
    int n = parentSize;
    *returnSize = n;

    int *ans = calloc(n, sizeof(int));
    IntVector *g_old = malloc(sizeof(IntVector) * n);
    for (int i = 0; i < n; i++) iv_init(&g_old[i]);
    for (int i = 1; i < n; i++) {
        iv_push(&g_old[parent[i]], i);
    }

    IntVector records[26];
    for (int i = 0; i < 26; i++) {
        iv_init(&records[i]);
    }
    operate(0, g_old, records, ans, s);

    for (int i = 0; i < n; i++) {
        iv_free(&g_old[i]);
    }
    free(g_old);
    for (int i = 0; i < 26; i++) {
        iv_free(&records[i]);
    }
    return ans;
}
```

```JavaScript
var findSubtreeSizes = function(parent, s) {
    const n = parent.length;

    const gOld = {};
    for (let i = 1; i < n; i++) {
        if (!gOld[parent[i]]) {
            gOld[parent[i]] = [];
        }
        gOld[parent[i]].push(i);
    }

    const records = {};
    const ans = new Array(n).fill(0);

    function operate(u) {
        ans[u] += 1;
        if (!records[s[u]]) {
            records[s[u]] = [];
        }
        records[s[u]].push(u);

        const children = gOld[u] || [];
        for (const v of children) {
            operate(v);
            const rec = records[s[v]] || [];
            const uNew = rec.length ? rec[rec.length - 1] : u;
            ans[uNew] += ans[v];
        }

        records[s[u]].pop();
    }

    operate(0);
    return ans;
};
```

```TypeScript
function findSubtreeSizes(parent: number[], s: string): number[] {
    const n = parent.length;

    const gOld: Record<number, number[]> = {};
    for (let i = 1; i < n; i++) {
        if (!gOld[parent[i]]) {
            gOld[parent[i]] = [];
        }
        gOld[parent[i]].push(i);
    }

    const records: Record<string, number[]> = {};
    const ans: number[] = new Array(n).fill(0);

    function operate(u: number): void {
        ans[u] += 1;
        if (!records[s[u]]) {
            records[s[u]] = [];
        }
        records[s[u]].push(u);

        const children = gOld[u] || [];
        for (const v of children) {
            operate(v);
            const rec = records[s[v]] || [];
            const uNew = rec.length ? rec[rec.length - 1] : u;
            ans[uNew] += ans[v];
        }

        records[s[u]].pop();
    }

    operate(0);
    return ans;
}
```

```Rust
use std::collections::HashMap;

impl Solution {
    pub fn find_subtree_sizes(parent: Vec<i32>, s: String) -> Vec<i32> {
        let n = parent.len();
        let sb = s.as_bytes();

        let mut g_old: HashMap<usize, Vec<usize>> = HashMap::new();
        for i in 1..n {
            g_old.entry(parent[i] as usize).or_insert_with(Vec::new).push(i);
        }

        let mut records: HashMap<u8, Vec<usize>> = HashMap::new();
        let mut ans: Vec<i64> = vec![0; n];

        fn operate(
            u: usize,
            g_old: &HashMap<usize, Vec<usize>>,
            records: &mut HashMap<u8, Vec<usize>>,
            ans: &mut Vec<i64>,
            sb: &[u8],
        ) {
            ans[u] += 1;
            records.entry(sb[u]).or_insert_with(Vec::new).push(u);

            if let Some(children) = g_old.get(&u) {
                for &v in children {
                    operate(v, g_old, records, ans, sb);
                    let u_new = match records.get(&sb[v]) {
                        Some(rec) if !rec.is_empty() => *rec.last().unwrap(),
                        _ => u,
                    };
                    ans[u_new] += ans[v];
                }
            }

            records.get_mut(&sb[u]).unwrap().pop();
        }

        operate(0, &g_old, &mut records, &mut ans, sb);
        ans.into_iter().map(|x| x as i32).collect()
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是树中节点的数目。每个节点只会被遍历一次，并且恰好入栈和出栈各一次。
- 空间复杂度：$O(n)$，即为树的邻接表、哈希表中的栈以及递归搜索栈需要使用的空间。
