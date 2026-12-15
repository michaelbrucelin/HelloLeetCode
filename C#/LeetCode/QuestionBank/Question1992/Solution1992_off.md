### [找到所有的农场组](https://leetcode.cn/problems/find-all-groups-of-farmland/solutions/4063816/zhao-dao-suo-you-de-nong-chang-zu-by-lee-pgem/)

#### 方法一：模拟

**思路与算法**

题目保证每个农场组都是一个完整的矩形，且不同农场组之间不会在上下左右四个方向相邻。因此，我们可以先找到每个农场组的左上角，再确定其右下角。

从上到下、从左到右遍历矩阵。对于格子 $(i,j)$，如果它是一个农场组的左上角，则需要满足以下三个条件：

1. $land[i][j]=1$，即当前格子是农场土地。
2. $i=0$ 或者 $land[i-1][j]=0$，即上方不存在农场土地。
3. $j=0$ 或者 $land[i][j-1]=0$，即左方不存在农场土地。

这三个条件也足以确定一个农场组的左上角。因为矩形内任何一个不是左上角的格子，要么不在矩形的第一行，上方有同组的农场土地；要么不在矩形的第一列，左方有同组的农场土地。因此，每个农场组恰好只有左上角能够满足上述条件。

找到左上角 $(i,j)$ 后，令 $r=i,c=j$，分别确定下边界和右边界：

- 沿第 $j$ 列向下移动 $r$，直到到达矩阵边界，或者下一个格子为 $0$。
- 沿第 $i$ 行向右移动 $c$，直到到达矩阵边界，或者下一个格子为 $0$。

由于农场组是完整的矩形，$(r,c)$ 就是其右下角，将 $[i,j,r,c]$ 加入答案即可。继续遍历矩阵，就能找到所有农场组。如果矩阵中没有农场土地，答案自然为空数组。

**代码**

```C++
class Solution {
public:
    vector<vector<int>> findFarmland(vector<vector<int>>& land) {
        int m = land.size(), n = land[0].size();
        vector<vector<int>> ans;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (land[i][j] == 0 || (i > 0 && land[i - 1][j] == 1) ||
                    (j > 0 && land[i][j - 1] == 1)) {
                    continue;
                }
                int r = i, c = j;
                while (r + 1 < m && land[r + 1][j] == 1) {
                    r++;
                }
                while (c + 1 < n && land[i][c + 1] == 1) {
                    c++;
                }
                ans.push_back({i, j, r, c});
            }
        }
        return ans;
    }
};
```

```Java
class Solution {
    public int[][] findFarmland(int[][] land) {
        int m = land.length, n = land[0].length;
        List<int[]> ans = new ArrayList<>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (land[i][j] == 0 || (i > 0 && land[i - 1][j] == 1) ||
                    (j > 0 && land[i][j - 1] == 1)) {
                    continue;
                }
                int r = i, c = j;
                while (r + 1 < m && land[r + 1][j] == 1) {
                    r++;
                }
                while (c + 1 < n && land[i][c + 1] == 1) {
                    c++;
                }
                ans.add(new int[]{i, j, r, c});
            }
        }
        return ans.toArray(new int[ans.size()][]);
    }
}
```

```Python
class Solution:
    def findFarmland(self, land: list[list[int]]) -> list[list[int]]:
        m, n = len(land), len(land[0])
        ans = []
        for i in range(m):
            for j in range(n):
                if (land[i][j] == 0 or (i > 0 and land[i - 1][j] == 1) or
                    (j > 0 and land[i][j - 1] == 1)):
                    continue
                r, c = i, j
                while r + 1 < m and land[r + 1][j] == 1:
                    r += 1
                while c + 1 < n and land[i][c + 1] == 1:
                    c += 1
                ans.append([i, j, r, c])
        return ans
```

```Go
func findFarmland(land [][]int) [][]int {
    m, n := len(land), len(land[0])
    ans := [][]int{}
    for i := 0; i < m; i++ {
        for j := 0; j < n; j++ {
            if land[i][j] == 0 || (i > 0 && land[i-1][j] == 1) ||
                (j > 0 && land[i][j-1] == 1) {
                continue
            }
            r, c := i, j
            for r+1 < m && land[r+1][j] == 1 {
                r++
            }
            for c+1 < n && land[i][c+1] == 1 {
                c++
            }
            ans = append(ans, []int{i, j, r, c})
        }
    }
    return ans
}
```

```CSharp
public class Solution {
    public int[][] FindFarmland(int[][] land) {
        int m = land.Length, n = land[0].Length;
        var ans = new List<int[]>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (land[i][j] == 0 || (i > 0 && land[i - 1][j] == 1) ||
                    (j > 0 && land[i][j - 1] == 1)) {
                    continue;
                }
                int r = i, c = j;
                while (r + 1 < m && land[r + 1][j] == 1) {
                    r++;
                }
                while (c + 1 < n && land[i][c + 1] == 1) {
                    c++;
                }
                ans.Add(new int[]{i, j, r, c});
            }
        }
        return ans.ToArray();
    }
}
```

```C
int** findFarmland(int** land, int landSize, int* landColSize,
                   int* returnSize, int** returnColumnSizes) {
    int m = landSize, n = landColSize[0];
    int capacity = 4;
    int** ans = malloc(capacity * sizeof(int*));
    *returnColumnSizes = malloc(capacity * sizeof(int));
    *returnSize = 0;
    for (int i = 0; i < m; i++) {
        for (int j = 0; j < n; j++) {
            if (land[i][j] == 0 || (i > 0 && land[i - 1][j] == 1) ||
                (j > 0 && land[i][j - 1] == 1)) {
                continue;
            }
            int r = i, c = j;
            while (r + 1 < m && land[r + 1][j] == 1) {
                r++;
            }
            while (c + 1 < n && land[i][c + 1] == 1) {
                c++;
            }
            if (*returnSize == capacity) {
                capacity *= 2;
                ans = realloc(ans, capacity * sizeof(int*));
                *returnColumnSizes = realloc(*returnColumnSizes, capacity * sizeof(int));
            }
            int* group = malloc(4 * sizeof(int));
            group[0] = i;
            group[1] = j;
            group[2] = r;
            group[3] = c;
            ans[*returnSize] = group;
            (*returnColumnSizes)[*returnSize] = 4;
            (*returnSize)++;
        }
    }
    return ans;
}
```

```JavaScript
var findFarmland = function(land) {
    const m = land.length, n = land[0].length;
    const ans = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (land[i][j] === 0 || (i > 0 && land[i - 1][j] === 1) ||
                (j > 0 && land[i][j - 1] === 1)) {
                continue;
            }
            let r = i, c = j;
            while (r + 1 < m && land[r + 1][j] === 1) {
                r++;
            }
            while (c + 1 < n && land[i][c + 1] === 1) {
                c++;
            }
            ans.push([i, j, r, c]);
        }
    }
    return ans;
};
```

```TypeScript
function findFarmland(land: number[][]): number[][] {
    const m = land.length, n = land[0].length;
    const ans: number[][] = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (land[i][j] === 0 || (i > 0 && land[i - 1][j] === 1) ||
                (j > 0 && land[i][j - 1] === 1)) {
                continue;
            }
            let r = i, c = j;
            while (r + 1 < m && land[r + 1][j] === 1) {
                r++;
            }
            while (c + 1 < n && land[i][c + 1] === 1) {
                c++;
            }
            ans.push([i, j, r, c]);
        }
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn find_farmland(land: Vec<Vec<i32>>) -> Vec<Vec<i32>> {
        let (m, n) = (land.len(), land[0].len());
        let mut ans = Vec::new();
        for i in 0..m {
            for j in 0..n {
                if land[i][j] == 0 || (i > 0 && land[i - 1][j] == 1) ||
                    (j > 0 && land[i][j - 1] == 1) {
                    continue;
                }
                let (mut r, mut c) = (i, j);
                while r + 1 < m && land[r + 1][j] == 1 {
                    r += 1;
                }
                while c + 1 < n && land[i][c + 1] == 1 {
                    c += 1;
                }
                ans.push(vec![i as i32, j as i32, r as i32, c as i32]);
            }
        }
        ans
    }
}
```

**复杂度分析**

- 空间复杂度：$O(1)$。只使用了若干额外变量，不计入返回结果占用的空间，
