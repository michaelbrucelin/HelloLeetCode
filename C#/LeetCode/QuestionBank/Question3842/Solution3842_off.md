### [切换打开灯泡](https://leetcode.cn/problems/toggle-light-bulbs/solutions/4068350/qie-huan-da-kai-deng-pao-by-leetcode-sol-m0at/)

#### 方法一：模拟灯泡开关状态

**思路与算法**

用一个数组 $on$ 来记录灯泡的开关状态，初始时每个灯泡都是关闭的，因此将 $on$ 中的元素初始化为 $false$。在遍历 $bulbs$ 的过程中对每一个元素对应的状态取反，表示改变灯泡的开关状态。最后遍历 $on$ 中的状态，对于每个开着的灯泡，将其编号记入 $ans$ 中即可，这样也可以保证答案中的编号有序。

**代码**

```C++
class Solution {
public:
    vector<int> toggleLightBulbs(vector<int>& bulbs) {
        vector<bool> on(101, false);
        vector<int> ans;
        for (const int& bulb : bulbs) {
            on[bulb] = !on[bulb];
        }
        for (int i = 1; i <= 100; ++i) {
            if (on[i]) {
                ans.push_back(i);
            }
        }
        return ans;
    }
};
```

```Java
class Solution {
    public List<Integer> toggleLightBulbs(List<Integer> bulbs) {
        boolean[] on = new boolean[101];
        List<Integer> ans = new ArrayList<>();
        for (int bulb : bulbs) {
            on[bulb] = !on[bulb];
        }
        for (int i = 1; i <= 100; ++i) {
            if (on[i]) {
                ans.add(i);
            }
        }
        return ans;
    }
}
```

```Python
class Solution:
    def toggleLightBulbs(self, bulbs: List[int]) -> List[int]:
        on = [False] * 101
        ans = []
        for bulb in bulbs:
            on[bulb] = not on[bulb]
        for i in range(1, 101):
            if on[i]:
                ans.append(i)
        return ans
```

```CSharp
public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        bool[] on = new bool[101];
        List<int> ans = new List<int>();
        foreach (int bulb in bulbs) {
            on[bulb] = !on[bulb];
        }
        for (int i = 1; i <= 100; ++i) {
            if (on[i]) {
                ans.Add(i);
            }
        }
        return ans;
    }
}
```

```JavaScript
var toggleLightBulbs = function(bulbs) {
    const on = new Array(101).fill(false);
    const ans = [];
    for (const bulb of bulbs) {
        on[bulb] = !on[bulb];
    }
    for (let i = 1; i <= 100; ++i) {
        if (on[i]) {
            ans.push(i);
        }
    }
    return ans;
};
```

```TypeScript
function toggleLightBulbs(bulbs: number[]): number[] {
    const on = new Array<boolean>(101).fill(false);
    const ans: number[] = [];
    for (const bulb of bulbs) {
        on[bulb] = !on[bulb];
    }
    for (let i = 1; i <= 100; ++i) {
        if (on[i]) {
            ans.push(i);
        }
    }
    return ans;
}
```

```Go
func toggleLightBulbs(bulbs []int) []int {
    var on [101]bool
    ans := []int{}
    for _, bulb := range bulbs {
        on[bulb] = !on[bulb]
    }
    for i := 1; i <= 100; i++ {
        if on[i] {
            ans = append(ans, i)
        }
    }
    return ans
}
```

```C
int* toggleLightBulbs(int* bulbs, int bulbsSize, int* returnSize) {
    bool on[101] = {false};
    int* ans = malloc(bulbsSize * sizeof(int));
    *returnSize = 0;
    for (int i = 0; i < bulbsSize; ++i) {
        int bulb = bulbs[i];
        on[bulb] = !on[bulb];
    }
    for (int i = 1; i <= 100; ++i) {
        if (on[i]) {
            ans[(*returnSize)++] = i;
        }
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn toggle_light_bulbs(bulbs: Vec<i32>) -> Vec<i32> {
        let mut on = [false; 101];
        let mut ans = Vec::new();
        for bulb in bulbs {
            let bulb = bulb as usize;
            on[bulb] = !on[bulb];
        }
        for i in 1..=100 {
            if on[i] {
                ans.push(i as i32);
            }
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n+d)$，其中 $n$ 为 $bulbs$ 的长度，$d=100$。
- 空间复杂度：$O(d)$，其中 $d=100$。

#### 方法二：统计每个灯泡状态改变次数

**思路与算法**

如果不使用数组模拟的话如何保证答案中编号有序呢？我们可以将编号从小到大排序，然后统计每个编号出现的次数，如果出现次数为奇数，则说明该灯泡最终是打开的，将其编号记入 $ans$ 中即可。

**代码**

```C++
class Solution {
public:
    vector<int> toggleLightBulbs(vector<int>& bulbs) {
        int cnt = 1;
        int n = bulbs.size();
        vector<int> ans;
        sort(bulbs.begin(), bulbs.end());
        for (int i = 0; i < n - 1; i++) {
            if (bulbs[i + 1] == bulbs[i]) {
                cnt++;
            } else {
                if (cnt & 1) {
                    ans.push_back(bulbs[i]);
                }
                cnt = 1;
            }
        }
        if (cnt & 1) {
            ans.push_back(bulbs[n - 1]);
        }
        return ans;
    }
};
```

```Java
class Solution {
    public List<Integer> toggleLightBulbs(List<Integer> bulbs) {
        int cnt = 1;
        int n = bulbs.size();
        List<Integer> ans = new ArrayList<>();
        Collections.sort(bulbs);
        for (int i = 0; i < n - 1; ++i) {
            if (bulbs.get(i + 1).equals(bulbs.get(i))) {
                ++cnt;
            } else {
                if ((cnt & 1) != 0) {
                    ans.add(bulbs.get(i));
                }
                cnt = 1;
            }
        }
        if ((cnt & 1) != 0) {
            ans.add(bulbs.get(n - 1));
        }
        return ans;
    }
}
```

```Python
class Solution:
    def toggleLightBulbs(self, bulbs: List[int]) -> List[int]:
        cnt = 1
        n = len(bulbs)
        ans = []
        bulbs.sort()
        for i in range(n - 1):
            if bulbs[i + 1] == bulbs[i]:
                cnt += 1
            else:
                if cnt & 1:
                    ans.append(bulbs[i])
                cnt = 1
        if cnt & 1:
            ans.append(bulbs[n - 1])
        return ans
```

```CSharp
public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        int cnt = 1;
        int n = bulbs.Count;
        List<int> ans = new List<int>();
        bulbs = bulbs.OrderBy(bulb => bulb).ToList();
        for (int i = 0; i < n - 1; ++i) {
            if (bulbs[i + 1] == bulbs[i]) {
                ++cnt;
            } else {
                if ((cnt & 1) != 0) {
                    ans.Add(bulbs[i]);
                }
                cnt = 1;
            }
        }
        if ((cnt & 1) != 0) {
            ans.Add(bulbs[n - 1]);
        }
        return ans;
    }
}
```

```JavaScript
var toggleLightBulbs = function(bulbs) {
    let cnt = 1;
    const n = bulbs.length;
    const ans = [];
    bulbs.sort((a, b) => a - b);
    for (let i = 0; i < n - 1; ++i) {
        if (bulbs[i + 1] === bulbs[i]) {
            ++cnt;
        } else {
            if (cnt & 1) {
                ans.push(bulbs[i]);
            }
            cnt = 1;
        }
    }
    if (cnt & 1) {
        ans.push(bulbs[n - 1]);
    }
    return ans;
};
```

```TypeScript
function toggleLightBulbs(bulbs: number[]): number[] {
    let cnt = 1;
    const n = bulbs.length;
    const ans: number[] = [];
    bulbs.sort((a, b) => a - b);
    for (let i = 0; i < n - 1; ++i) {
        if (bulbs[i + 1] === bulbs[i]) {
            ++cnt;
        } else {
            if (cnt & 1) {
                ans.push(bulbs[i]);
            }
            cnt = 1;
        }
    }
    if (cnt & 1) {
        ans.push(bulbs[n - 1]);
    }
    return ans;
}
```

```Go
func toggleLightBulbs(bulbs []int) []int {
    cnt := 1
    n := len(bulbs)
    ans := []int{}
    sort.Ints(bulbs)
    for i := 0; i < n-1; i++ {
        if bulbs[i+1] == bulbs[i] {
            cnt++
        } else {
            if cnt&1 != 0 {
                ans = append(ans, bulbs[i])
            }
            cnt = 1
        }
    }
    if cnt&1 != 0 {
        ans = append(ans, bulbs[n-1])
    }
    return ans
}
```

```C
static int cmp(const void* a, const void* b) {
    return *(const int*)a - *(const int*)b;
}

int* toggleLightBulbs(int* bulbs, int bulbsSize, int* returnSize) {
    int cnt = 1;
    int n = bulbsSize;
    int* ans = malloc(n * sizeof(int));
    *returnSize = 0;
    qsort(bulbs, n, sizeof(int), cmp);
    for (int i = 0; i < n - 1; ++i) {
        if (bulbs[i + 1] == bulbs[i]) {
            ++cnt;
        } else {
            if (cnt & 1) {
                ans[(*returnSize)++] = bulbs[i];
            }
            cnt = 1;
        }
    }
    if (cnt & 1) {
        ans[(*returnSize)++] = bulbs[n - 1];
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn toggle_light_bulbs(mut bulbs: Vec<i32>) -> Vec<i32> {
        let mut cnt = 1;
        let n = bulbs.len();
        let mut ans = Vec::new();
        bulbs.sort_unstable();
        for i in 0..n - 1 {
            if bulbs[i + 1] == bulbs[i] {
                cnt += 1;
            } else {
                if cnt & 1 != 0 {
                    ans.push(bulbs[i]);
                }
                cnt = 1;
            }
        }
        if cnt & 1 != 0 {
            ans.push(bulbs[n - 1]);
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\log n)$，其中 $n$ 为 $bulbs$ 的长度，复杂度瓶颈在于排序。
- 空间复杂度：$O(n)$，其中 $n$ 为 $bulbs$ 的长度。
