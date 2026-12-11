### [一次替换后的子序列](https://leetcode.cn/problems/subsequence-after-one-replacement/solutions/4063819/yi-ci-ti-huan-hou-de-zi-xu-lie-by-leetco-juf9/)

#### 方法一：动态规划 + 遍历源串

**思路与算法**

设字符串 $s$ 和 $t$ 的长度分别为 $n$ 和 $m$。如果 $n>m$，显然无法通过替换字符使 $s$ 成为 $t$ 的子序列，此时直接返回 $false$，下同。

若不允许替换字符，判断 $s$ 是否为 $t$ 的子序列的经典贪心策略为：顺次遍历 $s$，每次在 $t$ 中选择最左侧的第一个合法匹配位置，因为我们需要为 $s$ 后续尚未匹配的字符留出尽可能多的选择空间。该贪心性质是易证的。

现在考虑对 $s$ 中的字符进行至多一次替换，定义 $next(p,ch)$ 为从位置 $p$ 之后字符 $ch$ 下一次出现的最早位置，设当前遍历到 $s$ 的下标 $i$ 处的字符 $s[i]$，可以设如下状态：

- $dp[i][0]$ 表示未使用替换操作时，用 $s$ 的前缀 $s_0s_1\dots s_i$ 匹配 $t$ 能到达的最小下标。
- $dp[i][1]$ 表示至多一次替换操作后，用 $s$ 的前缀 $s_0s_1\dots s_i$ 匹配 $t$ 能到达的最小下标。

显然，$dp[i][0]$ 只能从未使用替换操作的状态转移，最优策略是以 $dp[i-1][0]$ 为起点，在 $t$ 中寻找下一个与 $s[i]$ 匹配的位置，即：

$$dp[i][0]=next(dp[i-1][0],s[i])$$

对于 $dp[i][1]$，若在本轮不使用替换操作，则从 $dp[i-1][1]$ 出发，寻找下一个与 $s[i]$ 匹配的位置；若在本轮使用替换操作，则从 $dp[i-1][0]$ 出发，由于此时不再受字符匹配条件的限制，直接选择下一个位置即可。取两种情况中到达的最小下标，即：

$$dp[i][1]=min\begin{cases}next(dp[i-1][1],s[i]) \\ dp[i-1][0]+1\end{cases}$$

这里要注意，因为 $s[i]$ 可能与目标字符一致，此时不算替换了字符，故 $dp[i][1]$ 表示的是使用**至多一次**替换操作的情况。

可以发现，状态转移时使用了前面提到的贪心策略。对于替换次数相同的状态，较早的匹配位置总能覆盖较晚的匹配位置的后续选择。因此，我们只需要保留最小的匹配下标，而无需记录其他可能的匹配位置，这种性质被称为**状态支配**。

上述动态规划过程可以进一步状态压缩。首先，由于每次状态转移仅依赖于前一轮的状态，我们可以将 $dp[i][0]$ 和 $dp[i][1]$ 简化为 $a$，b 两个状态变量。其次，$a$ 和 $b$ 均具有单调性，因为合法的匹配位置总是随着新字符的匹配右移。因此，我们可以直接将这两个状态变量作为指针，在 $t$ 上向右移动，以单调遍历的方式计算 $next$。若找不到匹配的位置，指针会自然移动到 $m$。

每轮更新结束后，若 $b\ge m$，说明使用至多一次替换操作也无法在 $t$ 中完成匹配，返回 $false$。若成功遍历完 $s$ 的所有字符，说明可以成功匹配，返回 $true$。

**代码**

```C++
class Solution {
public:
    bool canMakeSubsequence(string s, string t) {
        int n = s.size(), m = t.size();
        if (n > m) {
            return false;
        }

        int a = -1;
        int b = -1;

        for (char ch : s) {
            while (b + 1 < m && t[b + 1] != ch) {
                b++;
            }
            b = min(a + 1, b + 1);

            while (a + 1 < m && t[a + 1] != ch) {
                a++;
            }
            a++;

            if (b >= m) {
                return false;
            }
        }

        return true;
    }
};
```

```Java
class Solution {
    public boolean canMakeSubsequence(String s, String t) {
        int n = s.length(), m = t.length();
        if (n > m) {
            return false;
        }

        int a = -1;
        int b = -1;

        for (int i = 0; i < n; i++) {
            char ch = s.charAt(i);
            while (b + 1 < m && t.charAt(b + 1) != ch) {
                b++;
            }
            b = Math.min(a + 1, b + 1);

            while (a + 1 < m && t.charAt(a + 1) != ch) {
                a++;
            }
            a++;

            if (b >= m) {
                return false;
            }
        }

        return true;
    }
}
```

```Python
class Solution:
    def canMakeSubsequence(self, s: str, t: str) -> bool:
        m = len(t)
        if len(s) > m:
            return False

        a = -1
        b = -1

        for ch in s:
            nb = t.find(ch, b + 1)
            b = min(a + 1, m if nb == -1 else nb)

            na = t.find(ch, a + 1)
            a = m if na == -1 else na

            if b >= m:
                return False

        return True

```

```CSharp
public class Solution {
    public bool CanMakeSubsequence(string s, string t) {
        int m = t.Length;
        if (s.Length > m) {
            return false;
        }

        int a = -1;
        int b = -1;

        foreach (char ch in s) {
            while (b + 1 < m && t[b + 1] != ch) {
                b++;
            }
            b = Math.Min(a + 1, b + 1);

            while (a + 1 < m && t[a + 1] != ch) {
                a++;
            }
            a++;

            if (b >= m) {
                return false;
            }
        }

        return true;
    }
}
```

```Go
func canMakeSubsequence(s string, t string) bool {
    n, m := len(s), len(t)
    if n > m {
        return false
    }

    a := -1
    b := -1

    for i := 0; i < n; i++ {
        ch := s[i]
        for b+1 < m && t[b+1] != ch {
            b++
        }
        b = min(a+1, b+1)

        for a+1 < m && t[a+1] != ch {
            a++
        }
        a++

        if b >= m {
            return false
        }
    }

    return true
}
```

```C
bool canMakeSubsequence(char* s, char* t) {
    int n = strlen(s), m = strlen(t);
    if (n > m) {
        return false;
    }

    int a = -1;
    int b = -1;

    for (int i = 0; i < n; i++) {
        char ch = s[i];
        while (b + 1 < m && t[b + 1] != ch) {
            b++;
        }
        b = (a + 1 < b + 1) ? (a + 1) : (b + 1);

        while (a + 1 < m && t[a + 1] != ch) {
            a++;
        }
        a++;

        if (b >= m) {
            return false;
        }
    }

    return true;
}
```

```JavaScript
var canMakeSubsequence = function(s, t) {
    if (s.length > t.length) {
        return false;
    }

    let a = -1;
    let b = -1;

    for (const ch of s) {
        while (b + 1 < t.length && t[b + 1] !== ch) {
            b++;
        }
        b = Math.min(a + 1, b + 1);

        while (a + 1 < t.length && t[a + 1] !== ch) {
            a++;
        }
        a++;

        if (b >= t.length) {
            return false;
        }
    }

    return true;
};
```

```TypeScript
function canMakeSubsequence(s: string, t: string): boolean {
    if (s.length > t.length) {
        return false;
    }

    let a = -1;
    let b = -1;

    for (const ch of s) {
        while (b + 1 < t.length && t[b + 1] !== ch) {
            b++;
        }
        b = Math.min(a + 1, b + 1);

        while (a + 1 < t.length && t[a + 1] !== ch) {
            a++;
        }
        a++;

        if (b >= t.length) {
            return false;
        }
    }

    return true;
}
```

```Rust
impl Solution {
    pub fn can_make_subsequence(s: String, t: String) -> bool {
        let s = s.as_bytes();
        let t = t.as_bytes();
        let m = t.len() as isize;
        if s.len() > t.len() {
            return false;
        }

        let mut a: isize = -1;
        let mut b: isize = -1;

        for &ch in s {
            while b + 1 < m && t[(b + 1) as usize] != ch {
                b += 1;
            }
            b = (a + 1).min(b + 1);

            while a + 1 < m && t[(a + 1) as usize] != ch {
                a += 1;
            }
            a += 1;

            if b >= m {
                return false;
            }
        }

        true
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n+m)$，其中 $n$ 和 $m$ 分别是字符串 $s$ 和 $t$ 的长度。外层循环共遍历 $n$ 次；内层中指针 $a$ 单调递增，最多扫描 $m$ 次；指针 $b$ 只有在扫过之前的 $a$ 后才可能回退到 $a+1$，此时 $a$ 会随之至少推进到相同位置，因此 $b$ 的总扫描次数同样为 $O(m)$。
- 空间复杂度：$O(1)$，只用到常数个变量。

#### 方法二：动态规划 + 遍历目标串

**思路与算法**

与方法一对应，我们还可以将遍历对象改为 $t$，去维护当前前缀在 $s$ 中能匹配到的最长前缀长度。

我们可以依次遍历 $t$ 中的每个字符，维护两个状态变量 $a$ 和 $b$：

- $a$ 表示不使用替换操作时，$t$ 的当前前缀最多能匹配 $s$ 的前 $a$ 个字符，初始值为 $0$。
- $b$ 表示使用至多一次替换操作后，$t$ 的当前前缀最多能匹配 $s$ 的前 $b$ 个字符，初始值为 $0$。

类比方法一，这里的 $a$，b 其实也都是单调的指针，但由于反转了遍历对象，现在是用 $t$ 中的每个字符去匹配 $s$，不再需要用循环去寻找下一个字符的位置。当遍历到 $t$ 的当前字符 $ch$ 时，考虑状态转移：

- 更新 $b$ 时，有两种转移方式：
    - 若在当前位置使用替换操作，则由未使用替换操作的状态 $a$ 转移而来。此时不受字符匹配条件的限制，直接匹配 $s$ 的下一个字符，匹配长度为 $a+1$。
    - 若在当前位置不使用替换操作，则延续此前至多使用一次替换操作的状态 $b$。若 $ch=s[b]$（其中 $b<n$），则匹配长度增加 $1$；否则保持不变。

为了尽可能多地匹配 $s$ 的前缀，取所有转移得到的较大值，即：

$$b=\begin{cases}max(a+1,b+1) & b<n \& ch=s[b] \\ max(a+1,b) & otherwise\end{cases}$$

更新 $b$ 后，再更新 $a$：若 $ch=s[a]$（其中 $a<n$），则令 $a=a+1$；否则保持不变。

注意，更新 $b$ 时使用的 $a$ 和 $b$ 都是处理当前字符之前的状态。因此，原地更新时必须先更新 $b$，再更新 $a$。如果先更新 $a$，再用更新后的 $a+1$ 更新 $b$，就可能将 $t$ 的当前字符重复用于匹配 $s$ 中的两个字符。

遍历完字符串 $t$ 后，只要 $b\ge n$，就说明 $s$ 可以通过至多一次替换成为 $t$ 的子序列，返回 $true$；否则返回 $false$。

**代码**

```C++
class Solution {
public:
    bool canMakeSubsequence(string s, string t) {
        int n = s.size(), m = t.size();
        if (n > m) {
            return false;
        }

        int a = 0;
        int b = 0;

        for (char ch : t) {
            b = max(a + 1, (b < n && ch == s[b]) ? b + 1 : b);

            if (a < n && ch == s[a]) {
                a++;
            }
        }

        return b >= n;
    }
};
```

```Java
class Solution {
    public boolean canMakeSubsequence(String s, String t) {
        int n = s.length(), m = t.length();
        if (n > m) {
            return false;
        }

        int a = 0;
        int b = 0;

        for (int i = 0; i < m; i++) {
            char ch = t.charAt(i);
            b = Math.max(a + 1, (b < n && ch == s.charAt(b)) ? b + 1 : b);

            if (a < n && ch == s.charAt(a)) {
                a++;
            }
        }

        return b >= n;
    }
}
```

```Python
class Solution:
    def canMakeSubsequence(self, s: str, t: str) -> bool:
        n = len(s)
        if n > len(t):
            return False

        a = 0
        b = 0

        for ch in t:
            b = max(a + 1, b + 1 if b < n and ch == s[b] else b)

            if a < n and ch == s[a]:
                a += 1

        return b >= n

```

```CSharp
public class Solution {
    public bool CanMakeSubsequence(string s, string t) {
        int n = s.Length;
        if (n > t.Length) {
            return false;
        }

        int a = 0;
        int b = 0;

        foreach (char ch in t) {
            b = Math.Max(a + 1, (b < n && ch == s[b]) ? b + 1 : b);

            if (a < n && ch == s[a]) {
                a++;
            }
        }

        return b >= n;
    }
}
```

```Go
func canMakeSubsequence(s string, t string) bool {
    n, m := len(s), len(t)
    if n > m {
        return false
    }

    a := 0
    b := 0

    for i := 0; i < m; i++ {
        ch := t[i]
        if b < n && ch == s[b] {
            b++
        }
        b = max(a+1, b)

        if a < n && ch == s[a] {
            a++
        }
    }

    return b >= n
}
```

```C
bool canMakeSubsequence(char* s, char* t) {
    int n = strlen(s), m = strlen(t);
    if (n > m) {
        return false;
    }

    int a = 0;
    int b = 0;

    for (int i = 0; i < m; i++) {
        char ch = t[i];
        int nb = (b < n && ch == s[b]) ? (b + 1) : b;
        b = (a + 1 > nb) ? (a + 1) : nb;

        if (a < n && ch == s[a]) {
            a++;
        }
    }

    return b >= n;
}
```

```JavaScript
var canMakeSubsequence = function(s, t) {
    const n = s.length;
    if (n > t.length) {
        return false;
    }

    let a = 0;
    let b = 0;

    for (const ch of t) {
        b = Math.max(a + 1, (b < n && ch === s[b]) ? b + 1 : b);

        if (a < n && ch === s[a]) {
            a++;
        }
    }

    return b >= n;
};
```

```TypeScript
function canMakeSubsequence(s: string, t: string): boolean {
    const n = s.length;
    if (n > t.length) {
        return false;
    }

    let a = 0;
    let b = 0;

    for (const ch of t) {
        b = Math.max(a + 1, (b < n && ch === s[b]) ? b + 1 : b);

        if (a < n && ch === s[a]) {
            a++;
        }
    }

    return b >= n;
}
```

```Rust
impl Solution {
    pub fn can_make_subsequence(s: String, t: String) -> bool {
        let s = s.as_bytes();
        let t = t.as_bytes();
        let n = s.len();
        if n > t.len() {
            return false;
        }

        let mut a = 0;
        let mut b = 0;

        for &ch in t {
            let nb = if b < n && ch == s[b] { b + 1 } else { b };
            b = (a + 1).max(nb);

            if a < n && ch == s[a] {
                a += 1;
            }
        }

        b >= n
    }
}
```

**复杂度分析**

- 时间复杂度：$O(m)$，其中 $m$ 是字符串 $t$ 的长度。只需要遍历字符串 $t$ 一次，每次转移的时间复杂度为 $O(1)$。
- 空间复杂度：$O(1)$，只用到了常数个变量。

#### 方法三：前后缀分解

**思路与算法**

除了动态规划之外，我们也可以直接枚举替换的位置，将问题转化为前后缀匹配。

将 $s$ 至多替换一个字符后使其成为 $t$ 的子序列，可以等价于在 $s$ 中选定一个位置 $i$ 进行替换（不需要替换时可以看作将 $s[i]$ 替换为其自身），使得 $s$ 的前缀 $s_0s_1\dots s_{i-1}$ 与后缀 $s_{i+1}s_{i+2}\dots s_{n-1}$ 均为 $t$ 的子序列，且它们在 $t$ 中的匹配区间互不相交，且中间至少留出一个字符的位置来匹配 $s[i]$。

为了尽可能匹配成功，我们需要沿用方法一的贪心策略，让前缀在 $t$ 中的匹配尽可能靠左结束，相应地，后缀在 $t$ 中的匹配应该尽可能靠右开始：

- 设 $suf[k]$ 表示后缀 $s_ks_{k+1}\dots s_{n-1}$ 在 $t$ 中匹配时所能达到的最大起始下标，若无法匹配则记为 $-1$；特别地，空后缀对应的 $suf[n]=m$。
- 设 $pre$ 表示当前前缀 $s_0s_1\dots s_{i-1}$ 在 $t$ 中匹配时所能达到的最小结束下标，初始化 $pre$ 为 $-1$。

先从右向左扫描 $t$，倒序寻找 $s[n-1],s[n-2],\dots ,s[1]$ 最靠右的匹配位置，预处理出数组 $suf$。若某个字符无法在 $t$ 中找到匹配，则后续更长的后缀同样无法匹配，可以直接结束预处理。

接着从左向右枚举替换位置 $i$，留出 $s[i]$ 作为替换位，从下一个位置开始检查后缀 $s_{i+1}\dots s_{n-1}$ 的最远匹配起点 $suf[i+1]$。若满足 $suf[i+1]-pre\ge 2$，则说明 $t$ 中在 $pre$ 与 $suf[i+1]$ 之间至少存在一个位置可以匹配被替换后的 $s[i]$，直接返回 $true$。否则，将 $pre$ 向右推进到 $t$ 中下一个等于 $s[i]$ 的位置，更新前缀的最近匹配。

若 $pre\ge m$，说明当前前缀已无法匹配，直接结束循环。若枚举完所有替换位置均未成功，返回 $false$。

**代码**

```C++
class Solution {
public:
    bool canMakeSubsequence(string s, string t) {
        int n = s.size(), m = t.size();
        if (n > m) {
            return false;
        }

        vector<int> suf(n + 1, -1);
        suf[n] = m;
        int j = m - 1;
        for (int i = n - 1; i >= 1; i--) {
            while (j >= 0 && t[j] != s[i]) {
                j--;
            }
            if (j < 0) {
                break;
            }
            suf[i] = j;
            j--;
        }

        int pre = -1;
        for (int i = 0; i < n; i++) {
            if (suf[i + 1] - pre >= 2) {
                return true;
            }
            pre++;
            while (pre < m && t[pre] != s[i]) {
                pre++;
            }
            if (pre >= m) {
                break;
            }
        }

        return false;
    }
};
```

```Java
class Solution {
    public boolean canMakeSubsequence(String s, String t) {
        int n = s.length(), m = t.length();
        if (n > m) {
            return false;
        }

        int[] suf = new int[n + 1];
        Arrays.fill(suf, -1);
        suf[n] = m;
        int j = m - 1;
        for (int i = n - 1; i >= 1; i--) {
            while (j >= 0 && t.charAt(j) != s.charAt(i)) {
                j--;
            }
            if (j < 0) {
                break;
            }
            suf[i] = j;
            j--;
        }

        int pre = -1;
        for (int i = 0; i < n; i++) {
            if (suf[i + 1] - pre >= 2) {
                return true;
            }
            pre++;
            while (pre < m && t.charAt(pre) != s.charAt(i)) {
                pre++;
            }
            if (pre >= m) {
                break;
            }
        }

        return false;
    }
}
```

```Python
class Solution:
    def canMakeSubsequence(self, s: str, t: str) -> bool:
        n, m = len(s), len(t)
        if n > m:
            return False

        suf = [-1] * (n + 1)
        suf[n] = m
        j = m - 1
        for i in range(n - 1, 0, -1):
            while j >= 0 and t[j] != s[i]:
                j -= 1
            if j < 0:
                break
            suf[i] = j
            j -= 1

        pre = -1
        for i in range(n):
            if suf[i + 1] - pre >= 2:
                return True
            pre += 1
            while pre < m and t[pre] != s[i]:
                pre += 1
            if pre >= m:
                break

        return False

```

```CSharp
public class Solution {
    public bool CanMakeSubsequence(string s, string t) {
        int n = s.Length, m = t.Length;
        if (n > m) {
            return false;
        }

        int[] suf = new int[n + 1];
        Array.Fill(suf, -1);
        suf[n] = m;
        int j = m - 1;
        for (int i = n - 1; i >= 1; i--) {
            while (j >= 0 && t[j] != s[i]) {
                j--;
            }
            if (j < 0) {
                break;
            }
            suf[i] = j;
            j--;
        }

        int pre = -1;
        for (int i = 0; i < n; i++) {
            if (suf[i + 1] - pre >= 2) {
                return true;
            }
            pre++;
            while (pre < m && t[pre] != s[i]) {
                pre++;
            }
            if (pre >= m) {
                break;
            }
        }

        return false;
    }
}
```

```Go
func canMakeSubsequence(s string, t string) bool {
    n, m := len(s), len(t)
    if n > m {
        return false
    }

    suf := make([]int, n+1)
    for i := range suf {
        suf[i] = -1
    }
    suf[n] = m
    j := m - 1
    for i := n - 1; i >= 1; i-- {
        for j >= 0 && t[j] != s[i] {
            j--
        }
        if j < 0 {
            break
        }
        suf[i] = j
        j--
    }

    pre := -1
    for i := 0; i < n; i++ {
        if suf[i+1]-pre >= 2 {
            return true
        }
        pre++
        for pre < m && t[pre] != s[i] {
            pre++
        }
        if pre >= m {
            break
        }
    }

    return false
}
```

```C
bool canMakeSubsequence(char* s, char* t) {
    int n = strlen(s), m = strlen(t);
    if (n > m) {
        return false;
    }

    int* suf = (int*)malloc(sizeof(int) * (n + 1));
    for (int i = 0; i <= n; i++) {
        suf[i] = -1;
    }
    suf[n] = m;
    int j = m - 1;
    for (int i = n - 1; i >= 1; i--) {
        while (j >= 0 && t[j] != s[i]) {
            j--;
        }
        if (j < 0) {
            break;
        }
        suf[i] = j;
        j--;
    }

    int pre = -1;
    bool ans = false;
    for (int i = 0; i < n; i++) {
        if (suf[i + 1] - pre >= 2) {
            ans = true;
            break;
        }
        pre++;
        while (pre < m && t[pre] != s[i]) {
            pre++;
        }
        if (pre >= m) {
            break;
        }
    }

    free(suf);
    return ans;
}
```

```JavaScript
var canMakeSubsequence = function(s, t) {
    const n = s.length, m = t.length;
    if (n > m) {
        return false;
    }

    const suf = new Array(n + 1).fill(-1);
    suf[n] = m;
    let j = m - 1;
    for (let i = n - 1; i >= 1; i--) {
        while (j >= 0 && t[j] !== s[i]) {
            j--;
        }
        if (j < 0) {
            break;
        }
        suf[i] = j;
        j--;
    }

    let pre = -1;
    for (let i = 0; i < n; i++) {
        if (suf[i + 1] - pre >= 2) {
            return true;
        }
        pre++;
        while (pre < m && t[pre] !== s[i]) {
            pre++;
        }
        if (pre >= m) {
            break;
        }
    }

    return false;
};
```

```TypeScript
function canMakeSubsequence(s: string, t: string): boolean {
    const n = s.length, m = t.length;
    if (n > m) {
        return false;
    }

    const suf: number[] = new Array(n + 1).fill(-1);
    suf[n] = m;
    let j = m - 1;
    for (let i = n - 1; i >= 1; i--) {
        while (j >= 0 && t[j] !== s[i]) {
            j--;
        }
        if (j < 0) {
            break;
        }
        suf[i] = j;
        j--;
    }

    let pre = -1;
    for (let i = 0; i < n; i++) {
        if (suf[i + 1] - pre >= 2) {
            return true;
        }
        pre++;
        while (pre < m && t[pre] !== s[i]) {
            pre++;
        }
        if (pre >= m) {
            break;
        }
    }

    return false;
}
```

```Rust
impl Solution {
    pub fn can_make_subsequence(s: String, t: String) -> bool {
        let s = s.as_bytes();
        let t = t.as_bytes();
        let n = s.len();
        let m = t.len();
        if n > m {
            return false;
        }

        let mut suf = vec![-1isize; n + 1];
        suf[n] = m as isize;
        let mut j = m as isize - 1;
        for i in (1..n).rev() {
            while j >= 0 && t[j as usize] != s[i] {
                j -= 1;
            }
            if j < 0 {
                break;
            }
            suf[i] = j;
            j -= 1;
        }

        let mut pre: isize = -1;
        for i in 0..n {
            if suf[i + 1] - pre >= 2 {
                return true;
            }
            pre += 1;
            while pre < m as isize && t[pre as usize] != s[i] {
                pre += 1;
            }
            if pre >= m as isize {
                break;
            }
        }

        false
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n+m)$，其中 $n$ 和 $m$ 分别是字符串 $s$ 和 $t$ 的长度。预处理后缀最远匹配数组 $suf$ 时，指针 $j$ 从 $m-1$ 单调递减，时间复杂度为 $O(n+m)$；正向枚举替换位置并维护前缀最近匹配位置 $pre$ 时，指针 $pre$ 从 $-1$ 单调递增，时间复杂度同样为 $O(n+m)$。
- 空间复杂度：$O(n)$，后缀最远匹配位置 $suf$ 需要 $O(n)$ 的空间。
