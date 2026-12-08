### [从 $O(nm)$ 到 $O(n+m)$（Python/Java/C++/Go）](https://leetcode.cn/problems/check-subtree-lcci/solutions/2875736/cong-onm-dao-onpythonjavacgo-by-endlessc-9m9v/?envType=problem-list-v2&envId=04xjKEs9)

#### 方法一：暴力匹配

下文把 $t_1$ 叫做 $root$，把 $t_2$ 叫做 $subRoot$。

对于二叉树 $root$ 中的每个节点 $node$，都与 $subRoot$ 计算一次 [100\. 相同的树](https://leetcode.cn/problems/same-tree/)，如果有匹配上的，则答案为 $true$。

##### 算法

1. 把 $checkSubTree$ 当作一个递归函数，直接用这个函数遍历二叉树 $root$ 的节点。
2. 如果当前节点是空节点，无法与 $subRoot$ 匹配，返回 $false$。
3. 如果当前节点与 $subRoot$ 是 [100\. 相同的树](https://leetcode.cn/problems/same-tree/)，返回 $true$。
4. 否则，递归左右子树，看看是否能找到匹配，如果找到则返回 $true$。

晕递归的同学可以看 [深刻理解递归【基础算法精讲 09】](https://leetcode.cn/link/?target=https%3A%2F%2Fwww.bilibili.com%2Fvideo%2FBV1UD4y1Y769%2F)。

```Python
class Solution:
    # 100. 相同的树
    def isSameTree(self, p: Optional[TreeNode], q: Optional[TreeNode]) -> bool:
        if p is None or q is None:
            return p is q  # 必须都是 None
        return p.val == q.val and \
            self.isSameTree(p.left, q.left) and \
            self.isSameTree(p.right, q.right)

    def checkSubTree(self, root: Optional[TreeNode], subRoot: Optional[TreeNode]) -> bool:
        if root is None:
            return False
        return self.isSameTree(root, subRoot) or \
            self.checkSubTree(root.left, subRoot) or \
            self.checkSubTree(root.right, subRoot)
```

```Java
class Solution {
    public boolean checkSubTree(TreeNode root, TreeNode subRoot) {
        if (root == null) {
            return false;
        }
        return isSameTree(root, subRoot) ||
               checkSubTree(root.left, subRoot) ||
               checkSubTree(root.right, subRoot);
    }

    // 100. 相同的树
    private boolean isSameTree(TreeNode p, TreeNode q) {
        if (p == null || q == null) {
            return p == q; // 必须都是 null
        }
        return p.val == q.val &&
               isSameTree(p.left, q.left) &&
               isSameTree(p.right, q.right);
    }
}
```

```C++
class Solution {
    // 100. 相同的树
    bool isSameTree(TreeNode* p, TreeNode* q) {
        if (p == nullptr || q == nullptr) {
            return p == q; // 必须都是 nullptr
        }
        return p->val == q->val &&
               isSameTree(p->left, q->left) &&
               isSameTree(p->right, q->right);
    }

public:
    bool checkSubTree(TreeNode* root, TreeNode* subRoot) {
        if (root == nullptr) {
            return false;
        }
        return isSameTree(root, subRoot) ||
               checkSubTree(root->left, subRoot) ||
               checkSubTree(root->right, subRoot);
    }
};
```

```Go
// 100. 相同的树
func isSameTree(p, q *TreeNode) bool {
    if p == nil || q == nil {
        return p == q // 必须都是 nil
    }
    return p.Val == q.Val &&
        isSameTree(p.Left, q.Left) &&
        isSameTree(p.Right, q.Right)
}

func checkSubTree(root, subRoot *TreeNode) bool {
    if root == nil {
        return false
    }
    return isSameTree(root, subRoot) ||
        checkSubTree(root.Left, subRoot) ||
        checkSubTree(root.Right, subRoot)
}
```

##### 复杂度分析

- 时间复杂度：$O(n\cdot min(n,m))$，其中 $n$ 是二叉树 $root$ 的节点个数，$m$ 是二叉树 $subRoot$ 的节点个数。理由见方法二。
- 空间复杂度：$O(n)$。无论 $m$ 大于 $n$ 还是小于 $n$，递归深度都不会超过 $O(n)$，所需的栈空间为 $O(n)$。

#### 方法二：只在高度相同时匹配

对于方法一，什么情况下会跑到 $O(n\cdot min(n,m))$？

如果两棵树都是链（比如节点只有左儿子没有右儿子），且所有节点值均为 $1$，那么每次匹配的时间是 $O(min(n,m))$，再算上总共匹配 $O(n)$ 次，总的时间复杂度是 $O(n\cdot min(n,m))$。

⚠**注意**：如果 $root$ 是一条长为 $4$ 的链，$subRoot$ 是一条长为 $2$ 的链，即使 $subRoot$ 与 $root$ 的**前两个**节点匹配，也不符合题目要求，因为 $root$ 的第二个节点还有儿子，而 $subRoot$ 没有。（另一个例子是题目的示例 $2$。）

定义节点 $node$ 的**高度**为 $node$ 到其最深叶子的路径上的节点个数。特别地，叶子的高度为 $1$。

设 $subRoot$ 的高度为 $h_s$。

设 $node$ 为 $root$ 中的节点。我们可以在匹配之前，先判断 $node$ 的高度是否等于 $h_s$，只有在相等时才做匹配。

这样做的时间复杂度是多少呢？

首先，对于 $root$ 中的两个**高度相同**的节点 $p$ 和 $q$（$p\ne q$），不可能出现 $p$ 是 $q$ 的祖先，或者 $q$ 是 $p$ 的祖先。因为如果 $p$ 是 $q$ 的祖先，那么 $p$ 的高度必然大于 $q$ 的高度，反之亦然。

其次，对于 $root$ 中的两个**高度相同**的节点 $p$ 和 $q$（$p\ne q$），子树 $p$ 和子树 $q$ 没有任何交集。假如有交集，说明从 $p$ 出发可以到达某个点 $node$，从 $q$ 出发也可以到达 $node$，但这只有在 $p$ 是 $q$ 的祖先，或者 $q$ 是 $p$ 的祖先时才成立，与两个节点高度相同矛盾。

所以，$root$ 中的所有与 $h_s$ 高度相同的节点，对应的子树两两不相交，这些子树的**节点个数之和**不超过 $n$，所以总的匹配次数也不会超过 $n$，下面代码中的 $dfs$ 的时间复杂度为 $O(n)$。

如何计算节点高度请看[【基础算法精讲 09】](https://leetcode.cn/link/?target=https%3A%2F%2Fwww.bilibili.com%2Fvideo%2FBV1UD4y1Y769%2F)。

```Python
class Solution:
    # 代码逻辑同 104. 二叉树的最大深度
    def getHeight(self, root: Optional[TreeNode]) -> int:
        if root is None:
            return 0
        left_h = self.getHeight(root.left)
        right_h = self.getHeight(root.right)
        return max(left_h, right_h) + 1

    # 100. 相同的树
    def isSameTree(self, p: Optional[TreeNode], q: Optional[TreeNode]) -> bool:
        if p is None or q is None:
            return p is q  # 必须都是 None
        return p.val == q.val and \
            self.isSameTree(p.left, q.left) and \
            self.isSameTree(p.right, q.right)

    def checkSubTree(self, root: Optional[TreeNode], subRoot: Optional[TreeNode]) -> bool:
        hs = self.getHeight(subRoot)

        # 返回 node 的高度，以及是否找到了 subRoot
        def dfs(node: Optional[TreeNode]) -> (int, bool):
            if node is None:
                return 0, False
            left_h, left_found = dfs(node.left)
            right_h, right_found = dfs(node.right)
            if left_found or right_found:
                return 0, True
            node_h = max(left_h, right_h) + 1
            return node_h, node_h == hs and self.isSameTree(node, subRoot)
        return dfs(root)[1]
```

```Java
class Solution {
    public boolean checkSubTree(TreeNode root, TreeNode subRoot) {
        int hs = getHeight(subRoot);
        return dfs(root, subRoot, hs).getValue();
    }

    // 代码逻辑同 104. 二叉树的最大深度
    private int getHeight(TreeNode root) {
        if (root == null) {
            return 0;
        }
        int leftH = getHeight(root.left);
        int rightH = getHeight(root.right);
        return Math.max(leftH, rightH) + 1;
    }

    // 100. 相同的树
    private boolean isSameTree(TreeNode p, TreeNode q) {
        if (p == null || q == null) {
            return p == q; // 必须都是 null
        }
        return p.val == q.val &&
               isSameTree(p.left, q.left) &&
               isSameTree(p.right, q.right);
    }

    // 返回 node 的高度，以及是否找到了 subRoot
    private Pair<Integer, Boolean> dfs(TreeNode node, TreeNode subRoot, int hs) {
        if (node == null) {
            return new Pair<>(0, false);
        }
        Pair<Integer, Boolean> left = dfs(node.left, subRoot, hs);
        Pair<Integer, Boolean> right = dfs(node.right, subRoot, hs);
        if (left.getValue() || right.getValue()) {
            return new Pair<>(0, true);
        }
        int nodeH = Math.max(left.getKey(), right.getKey()) + 1;
        return new Pair<>(nodeH, nodeH == hs && isSameTree(node, subRoot));
    }
}
```

```C++
class Solution {
    // 代码逻辑同 104. 二叉树的最大深度
    int getHeight(TreeNode* root) {
        if (root == nullptr) {
            return 0;
        }
        int left_h = getHeight(root->left);
        int right_h = getHeight(root->right);
        return max(left_h, right_h) + 1;
    }

    // 100. 相同的树
    bool isSameTree(TreeNode* p, TreeNode* q) {
        if (p == nullptr || q == nullptr) {
            return p == q; // 必须都是 nullptr
        }
        return p->val == q->val &&
               isSameTree(p->left, q->left) &&
               isSameTree(p->right, q->right);
    }

public:
    bool checkSubTree(TreeNode* root, TreeNode* subRoot) {
        int hs = getHeight(subRoot);

        // 返回 node 的高度，以及是否找到了 subRoot
        auto dfs = [&](auto&& dfs, TreeNode* node) -> pair<int, bool> {
            if (node == nullptr) {
                return {0, false};
            }
            auto [left_h, left_found] = dfs(dfs, node->left);
            auto [right_h, right_found] = dfs(dfs, node->right);
            if (left_found || right_found) {
                return {0, true};
            }
            int node_h = max(left_h, right_h) + 1;
            return {node_h, node_h == hs && isSameTree(node, subRoot)};
        };
        return dfs(dfs, root).second;
    }
};
```

```Go
// 代码逻辑同 104. 二叉树的最大深度
func getHeight(root *TreeNode) int {
    if root == nil {
        return 0
    }
    leftH := getHeight(root.Left)
    rightH := getHeight(root.Right)
    return max(leftH, rightH) + 1
}

// 100. 相同的树
func isSameTree(p, q *TreeNode) bool {
    if p == nil || q == nil {
        return p == q // 必须都是 nil
    }
    return p.Val == q.Val &&
        isSameTree(p.Left, q.Left) &&
        isSameTree(p.Right, q.Right)
}

func checkSubTree(root, subRoot *TreeNode) bool {
    hs := getHeight(subRoot)

    // 返回 node 的高度，以及是否找到了 subRoot
    var dfs func(*TreeNode) (int, bool)
    dfs = func(node *TreeNode) (int, bool) {
        if node == nil {
            return 0, false
        }
        leftH, leftFound := dfs(node.Left)
        rightH, rightFound := dfs(node.Right)
        if leftFound || rightFound {
            return 0, true
        }
        nodeH := max(leftH, rightH) + 1
        return nodeH, nodeH == hs && isSameTree(node, subRoot)
    }
    _, found := dfs(root)
    return found
}
```

#### 复杂度分析

- 时间复杂度：$O(n+m)$，其中 $n$ 是二叉树 $root$ 的节点个数，$m$ 是二叉树 $subRoot$ 的节点个数。注意当 $subRoot$ 的节点个数比 $n$ 还要多时，$dfs$ 并不会遍历 $subRoot$ 中的所有节点。其中 $O(m)$ 是计算 $subRoot$ 树高的时间，如果限制 $getHeight$ 递归访问的节点个数至多为 $n$，则可以做到 $O(n)$ 的时间复杂度。
- 空间复杂度：$O(n+m)$。如果限制 $getHeight$ 递归访问的节点个数至多为 $n$，则可以做到 $O(n)$ 的（栈）空间复杂度。

#### 分类题单

[如何科学刷题？](https://leetcode.cn/circle/discuss/RvFUtj/)

1. [滑动窗口与双指针（定长/不定长/单序列/双序列/三指针）](https://leetcode.cn/circle/discuss/0viNMK/)
2. [二分算法（二分答案/最小化最大值/最大化最小值/第K小）](https://leetcode.cn/circle/discuss/SqopEo/)
3. [单调栈（基础/矩形面积/贡献法/最小字典序）](https://leetcode.cn/circle/discuss/9oZFK9/)
4. [网格图（DFS/BFS/综合应用）](https://leetcode.cn/circle/discuss/YiXPXW/)
5. [位运算（基础/性质/拆位/试填/恒等式/思维）](https://leetcode.cn/circle/discuss/dHn9Vk/)
6. [图论算法（DFS/BFS/拓扑排序/最短路/最小生成树/二分图/基环树/欧拉路径）](https://leetcode.cn/circle/discuss/01LUak/)
7. [动态规划（入门/背包/状态机/划分/区间/状压/数位/数据结构优化/树形/博弈/概率期望）](https://leetcode.cn/circle/discuss/tXLS3i/)
8. [常用数据结构（前缀和/差分/栈/队列/堆/字典树/并查集/树状数组/线段树）](https://leetcode.cn/circle/discuss/mOr1u6/)
9. [数学算法（数论/组合/概率期望/博弈/计算几何/随机算法）](https://leetcode.cn/circle/discuss/IYT3ss/)
10. [贪心与思维（基本贪心策略/反悔/区间/字典序/数学/思维/脑筋急转弯/构造）](https://leetcode.cn/circle/discuss/g6KTKL/)
11. [链表、二叉树与一般树（前后指针/快慢指针/DFS/BFS/直径/LCA）](https://leetcode.cn/circle/discuss/K0n2gO/)
