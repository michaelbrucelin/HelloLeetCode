### [不同字符数量最多为 K 时的最少删除数](https://leetcode.cn/problems/minimum-deletions-for-at-most-k-distinct-characters/solutions/4066621/bu-tong-zi-fu-shu-liang-zui-duo-wei-k-sh-hegx/)

#### 方法一：贪心 + 排序

**思路与算法**

设字符串 $s$ 中有 $m$ 种不同的字符。若 $m\le k$，无需删除任何字符；若 $m>k$，则需要删除 $m-k$ 种字符。

当某种字符被删除时，必须删除该字符的所有出现位置。因此为了删除次数最少，我们优先删除出现次数少的字符。

使用长度为 $26$ 的数组，统计出现过的字符的频次。从小到大排序后，可能有未出现字符的频次 $0$ 排在最前面，因此我们直接对前 $26-k$ 项求和，即可得到需要删除的字符数。

**代码**

```C++
class Solution {
public:
    int minDeletion(string s, int k) {
        vector<int> cnt(26);
        for (char c : s) {
            ++cnt[c - 'a'];
        }
        sort(cnt.begin(), cnt.end());
        return accumulate(cnt.begin(), cnt.end() - k, 0);
    }
};
```

```Python
class Solution:
    def minDeletion(self, s: str, k: int) -> int:
        cnt = sorted(Counter(s).values(), reverse=True)
        return len(s) - sum(cnt[:k])
```

```Rust
impl Solution {
    pub fn min_deletion(s: String, k: i32) -> i32 {
        let mut cnt = [0; 26];
        for c in s.bytes() {
            cnt[(c - b'a') as usize] += 1;
        }
        cnt.sort_unstable();
        cnt[..cnt.len() - k as usize].iter().sum()
    }
}
```

```Java
class Solution {
    public int minDeletion(String s, int k) {
        int[] cnt = new int[26];
        for (char c : s.toCharArray()) {
            cnt[c - 'a']++;
        }
        Arrays.sort(cnt);
        int sum = 0;
        for (int i = 0; i < 26 - k; i++) {
            sum += cnt[i];
        }
        return sum;
    }
}
```

```CSharp
public class Solution {
    public int MinDeletion(string s, int k) {
        int[] cnt = new int[26];
        foreach (char c in s) {
            cnt[c - 'a']++;
        }
        Array.Sort(cnt);
        return cnt.Take(26 - k).Sum();
    }
}
```

```Go
func minDeletion(s string, k int) int {
    cnt := make([]int, 26)
    for _, c := range s {
        cnt[c-'a']++
    }
    sort.Ints(cnt)
    sum := 0
    for i := 0; i < 26-k; i++ {
        sum += cnt[i]
    }
    return sum
}
```

```C
int cmp(const void *a, const void *b) {
    return (*(int *)a) - (*(int *)b);
}

int minDeletion(char *s, int k) {
    int cnt[26] = {0};
    for (int i = 0; s[i] != '\0'; i++) {
        cnt[s[i] - 'a']++;
    }
    qsort(cnt, 26, sizeof(int), cmp);
    int sum = 0;
    for (int i = 0; i < 26 - k; i++) {
        sum += cnt[i];
    }
    return sum;
}
```

```JavaScript
var minDeletion = function(s, k) {
    const cnt = new Array(26).fill(0);
    for (const c of s) {
        cnt[c.charCodeAt(0) - 97]++;
    }
    cnt.sort((a, b) => a - b);
    let sum = 0;
    for (let i = 0; i < 26 - k; i++) {
        sum += cnt[i];
    }
    return sum;
};
```

```TypeScript
function minDeletion(s: string, k: number): number {
    const cnt: number[] = new Array(26).fill(0);
    for (const c of s) {
        cnt[c.charCodeAt(0) - 97]++;
    }
    cnt.sort((a, b) => a - b);
    let sum = 0;
    for (let i = 0; i < 26 - k; i++) {
        sum += cnt[i];
    }
    return sum;
}
```

**复杂度分析**

- 时间复杂度：$O(n+\vert \sum \vert \log \vert \sum \vert)$，其中 $n$ 为字符串 $s$ 的长度，$\sum $ 为字符串大小，本题中为 $26$。统计字符频次需要 $O(n)$ 的时间，排序至多 $\vert \sum \vert$ 个频次需要 $O(\vert \sum \vert \log \vert \sum \vert)$ 的时间。
- 空间复杂度：$O(\vert \sum \vert)$。频次数组或哈希表最多存储 $\vert \sum \vert$ 个频次。
