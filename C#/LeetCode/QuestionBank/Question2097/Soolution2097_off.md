### [合法重新排列数对]()

#### 方法一：有向图的欧拉通路

**思路与算法**

如果我们把数组 $pairs$ 中出现的每个数看成一个节点，$(start_i,end_i)$ 看成从 $start_i$ 到 $end_i$ 的一条有向边，那么 $pairs$ 的一个合法排列就对应着：

- 从节点 $pairs[0][0]$ 开始；
- 依次经过 $pairs[0][1],pairs[1][1],\dots ,pairs[n-1][1]$；

的一条路径，其中 $n$ 是数组 $pairs$ 的长度。这条路径经过了图上的每一条边恰好一次，是一条「欧拉通路」，因此我们的目标就是找出图上的任意一条欧拉通路。

求解欧拉通路可以使用深度优先搜索，这里对算法本身不再赘述，感兴趣的读者可以参考[「OI $Wiki$ — 欧拉图」](https://leetcode.cn/link/?target=https%3A%2F%2Foi-wiki.org%2Fgraph%2Feuler%2F) 或其它资料，我们一般使用 $Hierholzer$ 算法求解欧拉通路，在力扣平台上还有如下与欧拉回路或欧拉通路有关的题目：

- [「332. 重新安排行程」](https://leetcode-cn.com/problems/reconstruct-itinerary/)
- [「753. 破解保险箱」](https://leetcode-cn.com/problems/cracking-the-safe/)

对于本题而言，我们首先需要找到欧拉通路的起始节点：如果图中所有节点的入度和出度都相等，那么从任意节点开始都存在欧拉通路；如果图中存在一个节点的出度比入度恰好多 $1$，另一个节点的入度恰好比出度多 $1$，那么欧拉通路必须从前一个节点开始，到后一个节点结束。除此之外的有向图都不存在欧拉通路，本题保证了至少存在一个合法排列，因此图已经是上述的两种情况之一。

当我们确定起始节点后，就可以使用深度优先搜索求解欧拉通路了。如果我们得到的欧拉通路为：

$$v_1,v_2,v_3,\dots ,v_n,v_{n+1}$$

那么 $[[v_1,v_2],[v_2,v_3],\dots ,[v_n,v_{n+1}]]$ 就是一个合法排列。

**代码**

```C++
class Solution {
public:
    vector<vector<int>> validArrangement(vector<vector<int>>& pairs) {
        // 存储图
        unordered_map<int, vector<int>> edges;
        // 存储入度和出度
        unordered_map<int, int> indeg, outdeg;
        for (const auto& p: pairs) {
            int x = p[0], y = p[1];
            edges[x].push_back(y);
            ++indeg[y];
            ++outdeg[x];
        }

        // 寻找起始节点
        int start = pairs[0][0];
        for (const auto& [x, occ]: outdeg) {
            // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
            if (occ == indeg[x] + 1) {
                start = x;
                break;
            }
        }

        vector<vector<int>> ans;

        // 深度优先搜索（Hierholzer 算法）求解欧拉通路
        function<void(int)> dfs = [&](int u) {
            while (!edges[u].empty()) {
                int v = edges[u].back();
                edges[u].pop_back();
                dfs(v);
                ans.push_back({u, v});
            }
        };

        dfs(start);
        reverse(ans.begin(), ans.end());
        return ans;
    }
};
```

```Python
class Solution:
    def validArrangement(self, pairs: List[List[int]]) -> List[List[int]]:
        # 存储图
        edges = defaultdict(list)
        # 存储入度和出度
        indeg, outdeg = Counter(), Counter()
        for x, y in pairs:
            edges[x].append(y)
            indeg[y] += 1
            outdeg[x] += 1

        # 寻找起始节点
        start = pairs[0][0]
        for x in outdeg:
            # 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
            if outdeg[x] == indeg[x] + 1:
                start = x
                break

        ans = list()

        # 深度优先搜索（Hierholzer 算法）求解欧拉通路
        def dfs(u: int) -> None:
            while edges[u]:
                v = edges[u].pop()
                dfs(v)
                ans.append([u, v])

        dfs(start)
        return ans[::-1]
```

```Java
class Solution {
    public int[][] validArrangement(int[][] pairs) {
        // 存储图
        Map<Integer, List<Integer>> edges = new HashMap<>();
        // 存储入度和出度
        Map<Integer, Integer> indeg = new HashMap<>();
        Map<Integer, Integer> outdeg = new HashMap<>();

        for (int[] p : pairs) {
            int x = p[0], y = p[1];
            edges.computeIfAbsent(x, k -> new ArrayList<>()).add(y);
            indeg.merge(y, 1, Integer::sum);
            outdeg.merge(x, 1, Integer::sum);
        }

        // 寻找起始节点
        int start = pairs[0][0];
        for (Map.Entry<Integer, Integer> entry : outdeg.entrySet()) {
            int x = entry.getKey();
            int occ = entry.getValue();
            // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
            if (occ == indeg.getOrDefault(x, 0) + 1) {
                start = x;
                break;
            }
        }

        List<int[]> ans = new ArrayList<>();

        // 深度优先搜索（Hierholzer 算法）求解欧拉通路
        dfs(start, edges, ans);

        Collections.reverse(ans);
        return ans.toArray(new int[0][]);
    }

    private void dfs(int u, Map<Integer, List<Integer>> edges, List<int[]> ans) {
        List<Integer> neighbors = edges.getOrDefault(u, new ArrayList<>());
        while (!neighbors.isEmpty()) {
            int v = neighbors.remove(neighbors.size() - 1);
            dfs(v, edges, ans);
            ans.add(new int[]{u, v});
        }
    }
}
```

```CSharp
public class Solution {
    public int[][] ValidArrangement(int[][] pairs) {
        // 存储图
        Dictionary<int, List<int>> edges = new Dictionary<int, List<int>>();
        // 存储入度和出度
        Dictionary<int, int> indeg = new Dictionary<int, int>();
        Dictionary<int, int> outdeg = new Dictionary<int, int>();

        foreach (var p in pairs) {
            int x = p[0], y = p[1];
            if (!edges.ContainsKey(x)) {
                edges[x] = new List<int>();
            }
            edges[x].Add(y);

            if (!indeg.ContainsKey(y)) indeg[y] = 0;
            indeg[y]++;

            if (!outdeg.ContainsKey(x)) outdeg[x] = 0;
            outdeg[x]++;
        }

        // 寻找起始节点
        int start = pairs[0][0];
        foreach (var kvp in outdeg) {
            int x = kvp.Key;
            int occ = kvp.Value;
            // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
            if (occ == (indeg.ContainsKey(x) ? indeg[x] : 0) + 1) {
                start = x;
                break;
            }
        }

        List<int[]> ans = new List<int[]>();

        // 深度优先搜索（Hierholzer 算法）求解欧拉通路
        DFS(start, edges, ans);

        ans.Reverse();
        return ans.ToArray();
    }

    private void DFS(int u, Dictionary<int, List<int>> edges, List<int[]> ans) {
        if (!edges.ContainsKey(u)) {
            edges[u] = new List<int>();
        }
        while (edges[u].Count > 0) {
            int v = edges[u][edges[u].Count - 1];
            edges[u].RemoveAt(edges[u].Count - 1);
            DFS(v, edges, ans);
            ans.Add(new int[] { u, v });
        }
    }
}
```

```Go
func validArrangement(pairs [][]int) [][]int {
    // 存储图
    edges := make(map[int][]int)
    // 存储入度和出度
    indeg := make(map[int]int)
    outdeg := make(map[int]int)

    for _, p := range pairs {
        x, y := p[0], p[1]
        edges[x] = append(edges[x], y)
        indeg[y]++
        outdeg[x]++
    }

    // 寻找起始节点
    start := pairs[0][0]
    for x, occ := range outdeg {
        // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
        if occ == indeg[x]+1 {
            start = x
            break
        }
    }

    ans := [][]int{}

    // 深度优先搜索（Hierholzer 算法）求解欧拉通路
    var dfs func(int)
    dfs = func(u int) {
        for len(edges[u]) > 0 {
            v := edges[u][len(edges[u])-1]
            edges[u] = edges[u][:len(edges[u])-1]
            dfs(v)
            ans = append(ans, []int{u, v})
        }
    }

    dfs(start)

    // 反转结果
    for i, j := 0, len(ans)-1; i < j; i, j = i+1, j-1 {
        ans[i], ans[j] = ans[j], ans[i]
    }

    return ans
}
```

```C
typedef struct {
    int key;
    int val;
    UT_hash_handle hh;
} HashItem;

typedef struct IntListNode {
    int val;
    struct IntListNode* next;
} IntListNode;

typedef struct {
    int key;
    IntListNode* list;
    UT_hash_handle hh;
} GraphNode;

// 哈希表操作
HashItem *hashFindItem(HashItem **obj, int key) {
    HashItem *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    return pEntry;
}

void hashSetItem(HashItem **obj, int key, int val) {
    HashItem *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    if (pEntry == NULL) {
        pEntry = (HashItem *)malloc(sizeof(HashItem));
        pEntry->key = key;
        HASH_ADD_INT(*obj, key, pEntry);
    }
    pEntry->val = val;
}

int hashGetItem(HashItem **obj, int key) {
    HashItem *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    return pEntry ? pEntry->val : 0;
}

void hashFree(HashItem **obj) {
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, *obj, curr, tmp) {
        HASH_DEL(*obj, curr);
        free(curr);
    }
}

// 图节点哈希表操作
GraphNode *hashFindGraphNode(GraphNode **obj, int key) {
    GraphNode *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    return pEntry;
}

GraphNode *hashGetOrCreateGraphNode(GraphNode **obj, int key) {
    GraphNode *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    if (pEntry == NULL) {
        pEntry = (GraphNode *)malloc(sizeof(GraphNode));
        pEntry->key = key;
        pEntry->list = NULL;
        HASH_ADD_INT(*obj, key, pEntry);
    }
    return pEntry;
}

void hashFreeGraph(GraphNode **obj) {
    GraphNode *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, *obj, curr, tmp) {
        IntListNode *node = curr->list;
        while (node) {
            IntListNode *next = node->next;
            free(node);
            node = next;
        }
        HASH_DEL(*obj, curr);
        free(curr);
    }
}

int** validArrangement(int** pairs, int pairsSize, int* pairsColSize, int* returnSize, int** returnColumnSizes) {
    // 存储图
    GraphNode* edges = NULL;
    // 存储入度和出度
    HashItem* indeg = NULL;
    HashItem* outdeg = NULL;

    // 构建图
    for (int i = 0; i < pairsSize; i++) {
        int x = pairs[i][0];
        int y = pairs[i][1];

        GraphNode* node = hashGetOrCreateGraphNode(&edges, x);
        IntListNode* newNode = (IntListNode*)malloc(sizeof(IntListNode));
        newNode->val = y;
        newNode->next = node->list;
        node->list = newNode;

        hashSetItem(&indeg, y, hashGetItem(&indeg, y) + 1);
        hashSetItem(&outdeg, x, hashGetItem(&outdeg, x) + 1);

        hashGetOrCreateGraphNode(&edges, y);
    }

    // 寻找起始节点
    int start = pairs[0][0];
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, outdeg, curr, tmp) {
        if (curr->val == hashGetItem(&indeg, curr->key) + 1) {
            start = curr->key;
            break;
        }
    }

    // 分配结果数组
    int** ans = (int**)malloc(pairsSize * sizeof(int*));
    *returnColumnSizes = (int*)malloc(pairsSize * sizeof(int));
    int ansSize = 0;

    // 迭代式 Hierholzer 算法（避免递归）
    int* stack = (int*)malloc((pairsSize + 1) * sizeof(int));
    int stackTop = 0;
    stack[0] = start;

    // 临时存储路径
    int* path = (int*)malloc((pairsSize + 1) * sizeof(int));
    int pathSize = 0;

    while (stackTop >= 0) {
        int u = stack[stackTop];
        GraphNode* node = hashFindGraphNode(&edges, u);

        if (node && node->list != NULL) {
            // 还有未访问的边
            int v = node->list->val;
            IntListNode* temp = node->list;
            node->list = node->list->next;
            free(temp);
            stack[++stackTop] = v;
        } else {
            // 没有未访问的边，回溯
            path[pathSize++] = u;
            stackTop--;
        }
    }

    for (int i = pathSize - 1; i > 0; i--) {
        ans[ansSize] = (int*)malloc(2 * sizeof(int));
        ans[ansSize][0] = path[i];
        ans[ansSize][1] = path[i-1];
        (*returnColumnSizes)[ansSize] = 2;
        ansSize++;
    }
    *returnSize = ansSize;

    free(stack);
    free(path);
    hashFreeGraph(&edges);
    hashFree(&indeg);
    hashFree(&outdeg);

    return ans;
}
```

```JavaScript
var validArrangement = function(pairs) {
    // 存储图
    const edges = new Map();
    // 存储入度和出度
    const indeg = new Map();
    const outdeg = new Map();

    for (const p of pairs) {
        const x = p[0], y = p[1];
        if (!edges.has(x)) {
            edges.set(x, []);
        }
        edges.get(x).push(y);

        indeg.set(y, (indeg.get(y) || 0) + 1);
        outdeg.set(x, (outdeg.get(x) || 0) + 1);
    }

    // 寻找起始节点
    let start = pairs[0][0];
    for (const [x, occ] of outdeg) {
        // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
        if (occ === (indeg.get(x) || 0) + 1) {
            start = x;
            break;
        }
    }

    const ans = [];

    // 深度优先搜索（Hierholzer 算法）求解欧拉通路
    const dfs = (u) => {
        const neighbors = edges.get(u) || [];
        while (neighbors.length > 0) {
            const v = neighbors.pop();
            dfs(v);
            ans.push([u, v]);
        }
    };

    dfs(start);

    ans.reverse();
    return ans;
};
```

```TypeScript
function validArrangement(pairs: number[][]): number[][] {
    // 存储图
    const edges = new Map<number, number[]>();
    // 存储入度和出度
    const indeg = new Map<number, number>();
    const outdeg = new Map<number, number>();

    for (const p of pairs) {
        const x = p[0], y = p[1];
        if (!edges.has(x)) {
            edges.set(x, []);
        }
        edges.get(x)!.push(y);

        indeg.set(y, (indeg.get(y) || 0) + 1);
        outdeg.set(x, (outdeg.get(x) || 0) + 1);
    }

    // 寻找起始节点
    let start = pairs[0][0];
    for (const [x, occ] of outdeg) {
        // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
        if (occ === (indeg.get(x) || 0) + 1) {
            start = x;
            break;
        }
    }

    const ans: number[][] = [];

    // 深度优先搜索（Hierholzer 算法）求解欧拉通路
    const dfs = (u: number): void => {
        const neighbors = edges.get(u) || [];
        while (neighbors.length > 0) {
            const v = neighbors.pop()!;
            dfs(v);
            ans.push([u, v]);
        }
    };

    dfs(start);

    ans.reverse();
    return ans;
}
```

```Rust
use std::collections::HashMap;

impl Solution {
    pub fn valid_arrangement(pairs: Vec<Vec<i32>>) -> Vec<Vec<i32>> {
        // 存储图
        let mut edges: HashMap<i32, Vec<i32>> = HashMap::new();
        // 存储入度和出度
        let mut indeg: HashMap<i32, i32> = HashMap::new();
        let mut outdeg: HashMap<i32, i32> = HashMap::new();

        for p in &pairs {
            let x = p[0];
            let y = p[1];
            edges.entry(x).or_insert_with(Vec::new).push(y);
            *indeg.entry(y).or_insert(0) += 1;
            *outdeg.entry(x).or_insert(0) += 1;
        }

        // 寻找起始节点
        let mut start = pairs[0][0];
        for (&x, &occ) in &outdeg {
            // 如果有节点出度比入度恰好多 1，那么只有它才能是起始节点
            if occ == indeg.get(&x).unwrap_or(&0) + 1 {
                start = x;
                break;
            }
        }

        let mut ans: Vec<Vec<i32>> = Vec::new();

        // 深度优先搜索（Hierholzer 算法）求解欧拉通路
        fn dfs(u: i32, edges: &mut HashMap<i32, Vec<i32>>, ans: &mut Vec<Vec<i32>>) {
            while let Some(v) = edges.get_mut(&u).and_then(|neighbors| neighbors.pop()) {
                dfs(v, edges, ans);
                ans.push(vec![u, v]);
            }
        }

        dfs(start, &mut edges, &mut ans);

        ans.reverse();
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是数组 $pairs$ 的长度。图中有不超过 $n+1$ 个节点和 $n$ 条边，因此求解欧拉通路需要的时间为 $O(n)$。
- 空间复杂度：$O(n)$，即为存储图需要使用的空间。
