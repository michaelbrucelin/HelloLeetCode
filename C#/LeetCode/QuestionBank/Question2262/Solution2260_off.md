### [字符串的总引力](https://leetcode.cn/problems/total-appeal-of-a-string/solutions/4065128/zi-fu-chuan-de-zong-yin-li-by-leetcode-s-0oqa/)

#### 方法一：贡献法

**思路与算法**

字符串的**引力**定义为字符串中**不同**字符的数量。最直接的做法是枚举所有子串并逐个统计不同字符数，时间复杂度为 $O(n^2)$；当 $n$ 较大（例如 $10^5$）时会超时，因此需要进一步优化。

我们可以换一个角度：不去枚举子串，而是统计**每个位置上的字符对答案的贡献**，所有字符的贡献之和即为答案。

具体地，对于第 $i$ 个位置上的字符 $s_i$，我们统计：有多少个子串的引力是由 $s_i$「贡献」出来的？为了不重不漏，约定**每个子串只统计其中每种不同字符第一次出现的位置的贡献**。于是 $s_i$ 对某个子串有贡献，当且仅当：

- 子串包含位置 $i$；
- 子串中位置 $i$ 之前**没有出现过**字符 $s_i$。

记 $s_i$ 上一次出现的下标为 $last[i]$（若此前从未出现则为 $-1$）。以 s=“abbca”（$n=5$）为例：

| $i$ | $s_i$ | $last[s_i]$ | 左端点可选 | 右端点可选 | 存在贡献的子串 |
| -- | -- | -- | -- | -- | -- |
| $0$ | $a$ | $-1$ | $0$ | $0\sim 4$ | “a”,“ab”,“abb”,“abbc”,“abbca” |
| $1$ | $b$ | $-1$ | $0\sim 1$ | $1\sim 4$ | “b”,“bb”,“bbc”,“bbca”,“ab”,“abb”,“abbc”,“abbca” |
| $2$ | $b$ | $1$ | $2$ | $2\sim 4$ | “b”,“bc”,“bca” |
| $3$ | $c$ | $-1$ | $0\sim 3$ | $3\sim 4$ |$ “c”,“ca”,“bc”,“bca”,“bbc”,“bbca”,“abbc”,“abbca” |
| $4$ | $a$ | $0$ | $1\sim 4$ | $4$ | “a”,“ba”,“bba”,“abba” |

当 $s_i$ 计入贡献时，子串的左端点可以取 $last[s_i]+1$ 到 $i$ 之间的任意位置（这样位置 $i$ 之前才不会出现相同的 $s_i$），右端点可以取 $i$ 到 $n-1$ 之间的任意位置（这样才包含位置 $i$）。所以 $s_i$ 贡献的子串数为：

$$(i-last[s_i])\cdot (n-i)$$

将所有位置的贡献累加，即为答案：

$$ans=\sum\limits_{i=0}^{n-1}(i-last[s_i])\times (n-i)$$

**代码**

```C++
class Solution {
public:
    long long appealSum(string s) {
        vector<int> last(26, -1);
        int n = s.size();
        long long ans = 0;
        for (int i = 0; i < n; i++) {
            int c = s[i] - 'a';
            ans += 1LL * (i - last[c]) * (n - i);
            last[c] = i;
        }
        return ans;
    }
};
```

```Java
class Solution {
    public long appealSum(String s) {
        int[] last = new int[26];
        Arrays.fill(last, -1);
        int n = s.length();
        long ans = 0;
        for (int i = 0; i < n; i++) {
            int c = s.charAt(i) - 'a';
            ans += (long)(i - last[c]) * (n - i);
            last[c] = i;
        }
        return ans;
    }
}
```

```CSharp
public class Solution {
    public long AppealSum(string s) {
        int[] last = new int[26];
        Array.Fill(last, -1);
        int n = s.Length;
        long ans = 0;
        for (int i = 0; i < n; i++) {
            int c = s[i] - 'a';
            ans += (long)(i - last[c]) * (n - i);
            last[c] = i;
        }
        return ans;
    }
}
```

```Go
func appealSum(s string) int64 {
    last := make([]int, 26)
    for i := range last {
        last[i] = -1
    }
    n := len(s)
    var ans int64
    for i := 0; i < n; i++ {
        c := s[i] - 'a'
        ans += int64(i-last[c]) * int64(n-i)
        last[c] = i
    }
    return ans
}
```

```Python
class Solution:
    def appealSum(self, s: str) -> int:
        last = [-1] * 26
        n = len(s)
        ans = 0
        for i in range(n):
            c = ord(s[i]) - ord('a')
            ans += (i - last[c]) * (n - i)
            last[c] = i
        return ans
```

```C
long long appealSum(char* s) {
    int last[26];
    for (int i = 0; i < 26; i++) {
        last[i] = -1;
    }
    int n = strlen(s);
    long long ans = 0;
    for (int i = 0; i < n; i++) {
        int c = s[i] - 'a';
        ans += (long long)(i - last[c]) * (n - i);
        last[c] = i;
    }
    return ans;
}
```

```JavaScript
var appealSum = function(s) {
    const last = new Array(26).fill(-1);
    const n = s.length;
    let ans = 0;
    for (let i = 0; i < n; i++) {
        const c = s.charCodeAt(i) - 97;
        ans += (i - last[c]) * (n - i);
        last[c] = i;
    }
    return ans;
};
```

```TypeScript
function appealSum(s: string): number {
    const last: number[] = new Array(26).fill(-1);
    const n = s.length;
    let ans = 0;
    for (let i = 0; i < n; i++) {
        const c = s.charCodeAt(i) - 97;
        ans += (i - last[c]) * (n - i);
        last[c] = i;
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn appeal_sum(s: String) -> i64 {
        let mut last = vec![-1; 26];
        let n = s.len();
        let s = s.as_bytes();
        let mut ans: i64 = 0;
        for i in 0..n {
            let c = (s[i] - b'a') as usize;
            ans += (i as i64 - last[c]) * (n as i64 - i as i64);
            last[c] = i as i64;
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 为 $s$ 的长度。
- 空间复杂度：$O(\vert \sum \vert)$，其中 $\vert \sum \vert =26$ 是字符集合的大小。

#### 方法二：增量法

**思路与算法**

我们将所有子串按**末尾字符的下标**分组。若先分别求出每一组（即以同一个下标的字符为结尾的所有子串）的引力值之和，再全部累加，就得到了所有子串的引力值之和，也就是答案。

关键是相邻两组之间的关系：以 $s[i]$ 结尾的子串，都可以看作在以 $s[i-1]$ 结尾的子串末尾追加一个字符 $s[i]$ 得到。因此从左往右遍历 $s$ 时，只需考虑一个问题：把 $s[i]$ 追加到以 $s[i-1]$ 结尾的子串末尾后，这一组的引力值之和会增加多少？

- 若 $s[i]$ 此前**没有出现过**：以 $s[i-1]$ 结尾的子串共 $i$ 个（左端点可取 $0$ 到 $i-1$），追加后它们的引力值都增加 $1$，故引力值之和增加 $i$；再加上 $s[i]$ 单独组成的子串 $s[i..i]$ 贡献的 $1$，总增加量为 $i+1$。
- 若 $s[i]$ 此前**出现过**，设其上次出现的下标为 $j$：左端点落在 $[0,j]$ 范围的子串本就含有字符 $s[i]$，追加后引力值不变；左端点落在 $[j+1,i-1]$ 范围的子串不含 $s[i]$，追加后引力值都增加 $1$。后者共有 $i-j-1$ 个，故引力值之和增加 $i-j-1$；再加上 $s[i]$ 单独组成的子串贡献的 $1$，总增加量为 $i-j$。

只要把「未出现过」也记作 $last[s_i]=-1$，上述两种情况就能统一成一个式子：相邻组的引力值之和都增加 $i-last[s_i]$。

于是模拟这个过程：遍历 $s$ 时，用变量 $sum$ 维护「以当前字符结尾的所有子串」的引力值之和，用数组 $last$ 记录每个字符上次出现的下标（未出现记为 $-1$）。每遍历到位置 $i$，先让 $sum$ 增加 $i-last[s_i]$，再更新 $last[s_i]=i$，并把当前的 $sum$ 累加进答案。以 $s=“abbca”$ 为例，$sum$ 依次取 $1,3,4,8,12$，累加得到答案 $28$。

**代码**

```C++
class Solution {
public:
    long long appealSum(string s) {
        vector<int> last(26, -1);
        long long ans = 0;
        int sum = 0;
        for (int i = 0; i < s.size(); i++) {
            int c = s[i] - 'a';
            sum += i - last[c];
            ans += sum;
            last[c] = i;
        }

        return ans;
    }
};
```

```Java
class Solution {
    public long appealSum(String s) {
        int[] last = new int[26];
        java.util.Arrays.fill(last, -1);
        long ans = 0;
        int sum = 0;
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'a';
            sum += i - last[c];
            ans += sum;
            last[c] = i;
        }
        return ans;
    }
}
```

```CSharp
public class Solution {
    public long AppealSum(string s) {
        int[] last = new int[26];
        for (int i = 0; i < 26; i++) {
            last[i] = -1;
        }
        long ans = 0;
        int sum = 0;
        for (int i = 0; i < s.Length; i++) {
            int c = s[i] - 'a';
            sum += i - last[c];
            ans += sum;
            last[c] = i;
        }
        return ans;
    }
}
```

```Go
func appealSum(s string) int64 {
    last := make([]int, 26)
    for i := range last {
        last[i] = -1
    }
    var ans int64 = 0
    sum := 0
    for i := 0; i < len(s); i++ {
        c := int(s[i] - 'a')
        sum += i - last[c]
        ans += int64(sum)
        last[c] = i
    }
    return ans
}
```

```Python
class Solution:
    def appealSum(self, s: str) -> int:
        last = [-1] * 26
        ans = 0
        total = 0
        for i, ch in enumerate(s):
            c = ord(ch) - ord('a')
            total += i - last[c]
            ans += total
            last[c] = i
        return ans
```

```C
long long appealSum(char* s) {
    int last[26];
    for (int i = 0; i < 26; i++) last[i] = -1;
    long long ans = 0;
    int sum = 0;
    for (int i = 0; s[i] != '\0'; i++) {
        int c = s[i] - 'a';
        sum += i - last[c];
        ans += sum;
        last[c] = i;
    }
    return ans;
}
```

```JavaScript
var appealSum = function(s) {
    const last = new Array(26).fill(-1);
    let ans = 0;
    let sum = 0;
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        sum += i - last[c];
        ans += sum;
        last[c] = i;
    }
    return ans;
};
```

```TypeScript
function appealSum(s: string): number {
    const last: number[] = new Array(26).fill(-1);
    let ans = 0;
    let sum = 0;
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        sum += i - last[c];
        ans += sum;
        last[c] = i;
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn appeal_sum(s: String) -> i64 {
        let mut last = [-1i32; 26];
        let mut ans: i64 = 0;
        let mut sum: i32 = 0;
        for (i, b) in s.bytes().enumerate() {
            let c = (b - b'a') as usize;
            sum += i as i32 - last[c];
            ans += sum as i64;
            last[c] = i as i32;
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 为 $s$ 的长度。
- 空间复杂度：$O(\vert \sum \vert)$，其中 $\vert \sum \vert =26$ 是字符集合的大小。
