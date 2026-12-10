### [替换数组中的元素](https://leetcode.cn/problems/replace-elements-in-an-array/solutions/4062629/ti-huan-shu-zu-zhong-de-yuan-su-by-leetc-er4z/)

#### 方法一：哈希表 + 正序遍历

**思路与算法**

数组中的元素互不相同，因此我们可以使用哈希表 $pos$ 记录每个元素的下标。每次操作时，通过哈希表找到待替换元素的位置，完成替换后更新对应关系即可。

**代码**

```C++
class Solution {
public:
    vector<int> arrayChange(vector<int>& nums, vector<vector<int>>& operations) {
        int n = nums.size();
        unordered_map<int, int> pos;
        for (int i = 0; i < n; ++i) {
            pos[nums[i]] = i;
        }

        for (const auto& op: operations) {
            int x = op[0], y = op[1];
            int index = pos[x];
            nums[index] = y;
            pos.erase(x);
            pos[y] = index;
        }

        return nums;
    }
};
```

```Python
class Solution:
    def arrayChange(self, nums: list[int], operations: list[list[int]]) -> list[int]:
        n = len(nums)
        pos = {x: i for i, x in enumerate(nums)}

        for x, y in operations:
            index = pos[x]
            nums[index] = y
            pos.pop(x)
            pos[y] = index

        return nums
```

```Java
class Solution {
    public int[] arrayChange(int[] nums, int[][] operations) {
        int n = nums.length;
        Map<Integer, Integer> pos = new HashMap<>();
        for (int i = 0; i < n; i++) {
            pos.put(nums[i], i);
        }

        for (int[] op : operations) {
            int x = op[0], y = op[1];
            int index = pos.get(x);
            nums[index] = y;
            pos.remove(x);
            pos.put(y, index);
        }

        return nums;
    }
}
```

```CSharp
public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        int n = nums.Length;
        var pos = new Dictionary<int, int>();
        for (int i = 0; i < n; i++) {
            pos[nums[i]] = i;
        }

        foreach (var op in operations) {
            int x = op[0], y = op[1];
            int index = pos[x];
            nums[index] = y;
            pos.Remove(x);
            pos[y] = index;
        }

        return nums;
    }
}
```

```Go
func arrayChange(nums []int, operations [][]int) []int {
    n := len(nums)
    pos := make(map[int]int, n)
    for i := 0; i < n; i++ {
        pos[nums[i]] = i
    }

    for _, op := range operations {
        x, y := op[0], op[1]
        index := pos[x]
        nums[index] = y
        delete(pos, x)
        pos[y] = index
    }

    return nums
}
```

```C
typedef struct {
    int key;
    int val;
    UT_hash_handle hh;
} HashItem;

HashItem *hashFindItem(HashItem **obj, int key) {
    HashItem *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    return pEntry;
}

bool hashAddItem(HashItem **obj, int key, int val) {
    if (hashFindItem(obj, key)) {
        return false;
    }
    HashItem *pEntry = (HashItem *)malloc(sizeof(HashItem));
    pEntry->key = key;
    pEntry->val = val;
    HASH_ADD_INT(*obj, key, pEntry);
    return true;
}

int hashGetItem(HashItem **obj, int key, int defaultVal) {
    HashItem *pEntry = hashFindItem(obj, key);
    if (!pEntry) {
        return defaultVal;
    }
    return pEntry->val;
}

void hashFree(HashItem **obj) {
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, *obj, curr, tmp) {
        HASH_DEL(*obj, curr);
        free(curr);
    }
}

int* arrayChange(int* nums, int numsSize, int** operations, int operationsSize, int* operationsColSize, int* returnSize) {
    HashItem *pos = NULL;
    for (int i = 0; i < numsSize; i++) {
        hashAddItem(&pos, nums[i], i);
    }

    for (int i = 0; i < operationsSize; i++) {
        int x = operations[i][0], y = operations[i][1];
        int index = hashGetItem(&pos, x, 0);
        HashItem *pEntry = hashFindItem(&pos, x);
        if (pEntry) {
            HASH_DEL(pos, pEntry);
            free(pEntry);
        }

        nums[index] = y;
        hashAddItem(&pos, y, index);
    }

    hashFree(&pos);
    *returnSize = numsSize;
    return nums;
}
```

```JavaScript
var arrayChange = function(nums, operations) {
    const n = nums.length;
    const pos = new Map();
    for (let i = 0; i < n; i++) {
        pos.set(nums[i], i);
    }

    for (const [x, y] of operations) {
        const index = pos.get(x);
        nums[index] = y;
        pos.delete(x);
        pos.set(y, index);
    }

    return nums;
};
```

```TypeScript
function arrayChange(nums: number[], operations: number[][]): number[] {
    const n = nums.length;
    const pos = new Map<number, number>();
    for (let i = 0; i < n; i++) {
        pos.set(nums[i], i);
    }

    for (const [x, y] of operations) {
        const index = pos.get(x)!;
        nums[index] = y;
        pos.delete(x);
        pos.set(y, index);
    }

    return nums;
}
```

```Rust
use std::collections::HashMap;

impl Solution {
    pub fn array_change(nums: Vec<i32>, operations: Vec<Vec<i32>>) -> Vec<i32> {
        let mut nums = nums;
        let mut pos: HashMap<i32, usize> = HashMap::new();
        for (i, &v) in nums.iter().enumerate() {
            pos.insert(v, i);
        }

        for op in operations {
            let (x, y) = (op[0], op[1]);
            let index = pos.remove(&x).unwrap();
            nums[index] = y;
            pos.insert(y, index);
        }

        nums
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n+m)$，其中 $n$ 和 $m$ 分别是数组 $nums$ 和 $operations$ 的长度。
- 空间复杂度：$O(n)$，即为哈希表需要使用的空间。

#### 方法二：哈希表 + 逆序遍历

**思路与算法**

对于操作 $(x,y)$，x 的最终值就是 $y$ 经过后续操作后的最终值。因此，我们可以逆序遍历所有操作，保证处理 $(x,y)$ 时，$y$ 的最终值已经确定。

我们使用哈希表 $trans$ 保存这些最终值。未记录的元素在后续操作中不会被替换，其最终值仍然是它本身。逆序遍历结束后，根据 $trans$ 统一修改原数组即可。

**代码**

```C++
class Solution {
public:
    vector<int> arrayChange(vector<int>& nums, vector<vector<int>>& operations) {
        unordered_map<int, int> trans;
        int m = operations.size();
        for (int i = m - 1; i >= 0; --i) {
            int x = operations[i][0], y = operations[i][1];
            trans[x] = trans.count(y) ? trans[y] : y;
        }

        for (int& x: nums) {
            if (trans.count(x)) {
                x = trans[x];
            }
        }
        return nums;
    }
};
```

```Python
class Solution:
    def arrayChange(self, nums: list[int], operations: list[list[int]]) -> list[int]:
        trans = dict()
        for x, y in reversed(operations):
            trans[x] = trans.get(y, y)

        for i, x in enumerate(nums):
            nums[i] = trans.get(x, x)
        return nums
```

```Java
class Solution {
    public int[] arrayChange(int[] nums, int[][] operations) {
        Map<Integer, Integer> trans = new HashMap<>();
        int m = operations.length;
        for (int i = m - 1; i >= 0; --i) {
            int x = operations[i][0], y = operations[i][1];
            trans.put(x, trans.containsKey(y) ? trans.get(y) : y);
        }

        for (int i = 0; i < nums.length; i++) {
            if (trans.containsKey(nums[i])) {
                nums[i] = trans.get(nums[i]);
            }
        }
        return nums;
    }
}
```

```CSharp
public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        var trans = new Dictionary<int, int>();
        int m = operations.Length;
        for (int i = m - 1; i >= 0; --i) {
            int x = operations[i][0], y = operations[i][1];
            trans[x] = trans.ContainsKey(y) ? trans[y] : y;
        }

        for (int i = 0; i < nums.Length; i++) {
            if (trans.ContainsKey(nums[i])) {
                nums[i] = trans[nums[i]];
            }
        }
        return nums;
    }
}
```

```Go
func arrayChange(nums []int, operations [][]int) []int {
    trans := make(map[int]int)
    m := len(operations)
    for i := m - 1; i >= 0; i-- {
        x, y := operations[i][0], operations[i][1]
        if v, ok := trans[y]; ok {
            trans[x] = v
        } else {
            trans[x] = y
        }
    }

    for i, x := range nums {
        if v, ok := trans[x]; ok {
            nums[i] = v
        }
    }
    return nums
}
```

```C
typedef struct {
    int key;
    int val;
    UT_hash_handle hh;
} HashItem;

HashItem *hashFindItem(HashItem **obj, int key) {
    HashItem *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    return pEntry;
}

bool hashAddItem(HashItem **obj, int key, int val) {
    if (hashFindItem(obj, key)) {
        return false;
    }
    HashItem *pEntry = (HashItem *)malloc(sizeof(HashItem));
    pEntry->key = key;
    pEntry->val = val;
    HASH_ADD_INT(*obj, key, pEntry);
    return true;
}

bool hashSetItem(HashItem **obj, int key, int val) {
    HashItem *pEntry = hashFindItem(obj, key);
    if (!pEntry) {
        hashAddItem(obj, key, val);
    } else {
        pEntry->val = val;
    }
    return true;
}

int hashGetItem(HashItem **obj, int key, int defaultVal) {
    HashItem *pEntry = hashFindItem(obj, key);
    if (!pEntry) {
        return defaultVal;
    }
    return pEntry->val;
}

void hashFree(HashItem **obj) {
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, *obj, curr, tmp) {
        HASH_DEL(*obj, curr);
        free(curr);
    }
}

int* arrayChange(int* nums, int numsSize, int** operations, int operationsSize, int* operationsColSize, int* returnSize) {
    HashItem *trans = NULL;
    for (int i = operationsSize - 1; i >= 0; --i) {
        int x = operations[i][0], y = operations[i][1];
        int val = hashFindItem(&trans, y) ? hashGetItem(&trans, y, y) : y;
        hashSetItem(&trans, x, val);
    }

    for (int i = 0; i < numsSize; i++) {
        if (hashFindItem(&trans, nums[i])) {
            nums[i] = hashGetItem(&trans, nums[i], nums[i]);
        }
    }

    hashFree(&trans);
    *returnSize = numsSize;
    return nums;
}
```

```JavaScript
var arrayChange = function(nums, operations) {
    const trans = new Map();
    const m = operations.length;
    for (let i = m - 1; i >= 0; --i) {
        const [x, y] = operations[i];
        trans.set(x, trans.has(y) ? trans.get(y) : y);
    }

    for (let i = 0; i < nums.length; i++) {
        if (trans.has(nums[i])) {
            nums[i] = trans.get(nums[i]);
        }
    }
    return nums;
};
```

```TypeScript
function arrayChange(nums: number[], operations: number[][]): number[] {
    const trans = new Map<number, number>();
    const m = operations.length;
    for (let i = m - 1; i >= 0; --i) {
        const [x, y] = operations[i];
        trans.set(x, trans.has(y) ? trans.get(y)! : y);
    }

    for (let i = 0; i < nums.length; i++) {
        if (trans.has(nums[i])) {
            nums[i] = trans.get(nums[i])!;
        }
    }
    return nums;
}
```

```Rust
use std::collections::HashMap;

impl Solution {
    pub fn array_change(nums: Vec<i32>, operations: Vec<Vec<i32>>) -> Vec<i32> {
        let mut trans: HashMap<i32, i32> = HashMap::new();
        for op in operations.iter().rev() {
            let (x, y) = (op[0], op[1]);
            let val = *trans.get(&y).unwrap_or(&y);
            trans.insert(x, val);
        }

        nums.into_iter()
            .map(|x| *trans.get(&x).unwrap_or(&x))
            .collect()
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n+m)$，其中 $n$ 和 $m$ 分别是数组 $nums$ 和 $operations$ 的长度。
- 空间复杂度：$O(m)$，即为哈希表需要使用的空间。
