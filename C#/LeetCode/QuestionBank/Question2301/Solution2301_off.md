### [替换字符后匹配](https://leetcode.cn/problems/match-substring-after-replacement/solutions/4062628/ti-huan-zi-fu-hou-pi-pei-by-leetcode-sol-bwtj/)

#### 方法一：预处理哈希表 + 暴力枚举

**思路与算法**

本题只需要枚举 $s$ 中的每一个长度等于 $textitsub$ 长度的子串，判断 $sub$ 是否可以通过替换字符匹配 $s$ 的子串即可。

由于 $mapping$ 中 $old_i$ 可以重复，我们可以用一个哈希表来保存每个 $old_i$ 能够被替换成的字符的集合。这个哈希表的作用是：在每次 $s$ 子串中字符与 $sub$ 中字符不匹配时，查找是否有可以替换的字符，使得当前位置匹配成功。

在枚举子串的过程中，一旦某个位置的字符无法匹配，就跳过当前子串，进入下一个子串的枚举。如果枚举到 $sub$ 的结尾了，说明已经找到了能够匹配的子串，返回 $true$ 即可。如果枚举完所有子串还没有发现任何能够和 $sub$ 匹配的子串就返回 $false$。

**代码**

```C++
class Solution {
public:
    bool matchReplacement(string s, string sub, vector<vector<char>>& mappings) {
        int n = s.size();
        int m = sub.size();
        unordered_map<char, unordered_set<char>> mapping;
        for (const auto& p : mappings) {
            mapping[p[0]].insert(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++) {
            for (int j = 0; j < m; j++) {
                if (s[i + j] != sub[j] && mapping[sub[j]].find(s[i + j]) == mapping[sub[j]].end()) {
                    break;
                }
                if (j == m - 1) {
                    return true;
                }
            }
        }
        return false;
    }
};
```

```Java
class Solution {
    public boolean matchReplacement(String s, String sub, char[][] mappings) {
        int n = s.length();
        int m = sub.length();
        Map<Character, Set<Character>> mapping = new HashMap<>();
        for (char[] p : mappings) {
            mapping.computeIfAbsent(p[0], c -> new HashSet<>()).add(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++) {
            for (int j = 0; j < m; j++) {
                if (s.charAt(i + j) != sub.charAt(j)
                    && (!mapping.containsKey(sub.charAt(j)) || !mapping.get(sub.charAt(j)).contains(s.charAt(i + j)))) {
                    break;
                }
                if (j == m - 1) {
                    return true;
                }
            }
        }
        return false;
    }
}
```

```Python
class Solution:
    def matchReplacement(self, s: str, sub: str, mappings: List[List[str]]) -> bool:
        n = len(s)
        m = len(sub)
        mapping = defaultdict(set)
        for p in mappings:
            mapping[p[0]].add(p[1])
        for i in range(n - m + 1):
            for j in range(m):
                if s[i + j] != sub[j] and s[i + j] not in mapping[sub[j]]:
                    break
                if j == m - 1:
                    return True
        return False
```

```CSharp
public class Solution {
    public bool MatchReplacement(string s, string sub, char[][] mappings) {
        int n = s.Length;
        int m = sub.Length;
        Dictionary<char, HashSet<char>> mapping = new Dictionary<char, HashSet<char>>();
        foreach (char[] p in mappings) {
            if (!mapping.ContainsKey(p[0])) {
                mapping[p[0]] = new HashSet<char>();
            }
            mapping[p[0]].Add(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++) {
            for (int j = 0; j < m; j++) {
                if (s[i + j] != sub[j] && (!mapping.ContainsKey(sub[j]) || !mapping[sub[j]].Contains(s[i + j]))) {
                    break;
                }
                if (j == m - 1) {
                    return true;
                }
            }
        }
        return false;
    }
}
```

```JavaScript
var matchReplacement = function(s, sub, mappings) {
    const n = s.length;
    const m = sub.length;
    const mapping = new Map();
    for (const p of mappings) {
        if (!mapping.has(p[0])) {
            mapping.set(p[0], new Set());
        }
        mapping.get(p[0]).add(p[1]);
    }
    for (let i = 0; i < n - m + 1; i++) {
        for (let j = 0; j < m; j++) {
            if (s[i + j] !== sub[j] && !mapping.get(sub[j])?.has(s[i + j])) {
                break;
            }
            if (j === m - 1) {
                return true;
            }
        }
    }
    return false;
};
```

```TypeScript
function matchReplacement(s: string, sub: string, mappings: string[][]): boolean {
    const n = s.length;
    const m = sub.length;
    const mapping = new Map<string, Set<string>>();
    for (const p of mappings) {
        if (!mapping.has(p[0])) {
            mapping.set(p[0], new Set<string>());
        }
        mapping.get(p[0])!.add(p[1]);
    }
    for (let i = 0; i < n - m + 1; i++) {
        for (let j = 0; j < m; j++) {
            if (s[i + j] !== sub[j] && !mapping.get(sub[j])?.has(s[i + j])) {
                break;
            }
            if (j === m - 1) {
                return true;
            }
        }
    }
    return false;
}
```

```Go
func matchReplacement(s string, sub string, mappings [][]byte) bool {
    n := len(s)
    m := len(sub)
    mapping := make(map[byte]map[byte]bool)
    for _, p := range mappings {
        if mapping[p[0]] == nil {
            mapping[p[0]] = make(map[byte]bool)
        }
        mapping[p[0]][p[1]] = true
    }
    for i := 0; i < n-m+1; i++ {
        for j := 0; j < m; j++ {
            if s[i+j] != sub[j] && !mapping[sub[j]][s[i+j]] {
                break
            }
            if j == m-1 {
                return true
            }
        }
    }
    return false
}
```

```C
bool matchReplacement(char* s, char* sub, char** mappings, int mappingsSize, int* mappingsColSize) {
    (void)mappingsColSize;
    int n = strlen(s);
    int m = strlen(sub);
    bool mapping[128][128] = {false};
    for (int i = 0; i < mappingsSize; i++) {
        const char* p = mappings[i];
        mapping[(unsigned char)p[0]][(unsigned char)p[1]] = true;
    }
    for (int i = 0; i < n - m + 1; i++) {
        for (int j = 0; j < m; j++) {
            if (s[i + j] != sub[j] && !mapping[(unsigned char)sub[j]][(unsigned char)s[i + j]]) {
                break;
            }
            if (j == m - 1) {
                return true;
            }
        }
    }
    return false;
}
```

```Rust
impl Solution {
    pub fn match_replacement(s: String, sub: String, mappings: Vec<Vec<char>>) -> bool {
        let s = s.as_bytes();
        let sub = sub.as_bytes();
        let n = s.len();
        let m = sub.len();
        let mut mapping = std::collections::HashMap::<u8, std::collections::HashSet<u8>>::new();
        for p in &mappings {
            mapping.entry(p[0] as u8).or_default().insert(p[1] as u8);
        }
        for i in 0..n - m + 1 {
            for j in 0..m {
                if s[i + j] != sub[j] && !mapping.entry(sub[j]).or_default().contains(&s[i + j]) {
                    break;
                }
                if j == m - 1 {
                    return true;
                }
            }
        }
        false
    }
}
```

**复杂度分析**

- 时间复杂度：平均 $O(q+nm)$，其中 $n$ 和 $m$ 分别是 $s$ 和 $sub$ 的长度，$q$ 是 $mappings$ 的长度。预处理需要 $O(q)$ 时间。共有 $O(n)$ 个候选子串，每个子串最多检查 $O(m)$ 个字符，哈希查询的平均时间为 $O(1)$。
- 空间复杂度：哈希表最多保存 $O(\vert \sum \vert +min(q,\vert \sum \vert 2))$ 个外层键和替换关系，其中 $\sum$ 是字符集。题目固定 $\vert \sum \vert =62$。

#### 方法二：位运算 + 暴力枚举

**思路与算法**

我们可以用位掩码替换双层哈希，题目只使用大小写英文字母和数字共 $62$ 种字符，所以可以用一个 $64$ 位的变量来记录某个字符允许变成哪些字符。

令 $allowed[x]$ 的第 $y$ 位为 $1$，表示 $sub$ 中的字符 $x$ 可以匹配 $s$ 中的字符 $y$，初始化时把 $x$ 自己的那一位置置为 $1$，表示可以保留原字符。函数 $id$ 能够求出每个字符的唯一位置。判断是否匹配的过程可以参考方法一。

**代码**

```C++
class Solution {
    static int id(char c) {
        if ('0' <= c && c <= '9') {
            return c - '0';
        }
        if ('A' <= c && c <= 'Z') {
            return c - 'A' + 10;
        }
        return c - 'a' + 36;
    }
public:
    bool matchReplacement(string s, string sub, vector<vector<char>>& mappings) {
        int n = s.size();
        int m = sub.size();
        vector<long long> allowed(62);
        for (int i = 0; i < 62; i++) {
            allowed[i] = (long long) 1 << i;
        }
        for (const auto& p : mappings) {
            allowed[id(p[0])] |= (long long) 1 << id(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++) {
            for (int j = 0; j < m; j++) {
                if (!(allowed[id(sub[j])] & ((long long) 1 << id(s[i + j])))) {
                    break;
                }
                if (j == m - 1) {
                    return true;
                }
            }
        }
        return false;
    }
};
```

```Java
class Solution {
    private static int id(char c) {
        if ('0' <= c && c <= '9') {
            return c - '0';
        }
        if ('A' <= c && c <= 'Z') {
            return c - 'A' + 10;
        }
        return c - 'a' + 36;
    }

    public boolean matchReplacement(String s, String sub, char[][] mappings) {
        int n = s.length();
        int m = sub.length();
        long[] allowed = new long[62];
        for (int i = 0; i < 62; i++) {
            allowed[i] = 1L << i;
        }
        for (char[] p : mappings) {
            allowed[id(p[0])] |= 1L << id(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++) {
            for (int j = 0; j < m; j++) {
                if ((allowed[id(sub.charAt(j))] & (1L << id(s.charAt(i + j)))) == 0) {
                    break;
                }
                if (j == m - 1) {
                    return true;
                }
            }
        }
        return false;
    }
}
```

```CSharp
public class Solution {
    private static int id(char c) {
        if ('0' <= c && c <= '9') {
            return c - '0';
        }
        if ('A' <= c && c <= 'Z') {
            return c - 'A' + 10;
        }
        return c - 'a' + 36;
    }

    public bool MatchReplacement(string s, string sub, char[][] mappings) {
        int n = s.Length;
        int m = sub.Length;
        long[] allowed = new long[62];
        for (int i = 0; i < 62; i++) {
            allowed[i] = 1L << i;
        }
        foreach (char[] p in mappings) {
            allowed[id(p[0])] |= 1L << id(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++) {
            for (int j = 0; j < m; j++) {
                if ((allowed[id(sub[j])] & (1L << id(s[i + j]))) == 0) {
                    break;
                }
                if (j == m - 1) {
                    return true;
                }
            }
        }
        return false;
    }
}
```

```JavaScript
function id(c) {
    if ('0' <= c && c <= '9') {
        return c.charCodeAt(0) - '0'.charCodeAt(0);
    }
    if ('A' <= c && c <= 'Z') {
        return c.charCodeAt(0) - 'A'.charCodeAt(0) + 10;
    }
    return c.charCodeAt(0) - 'a'.charCodeAt(0) + 36;
}

var matchReplacement = function(s, sub, mappings) {
    const n = s.length;
    const m = sub.length;
    const allowed = new Array(62);
    for (let i = 0; i < 62; i++) {
        allowed[i] = 1n << BigInt(i);
    }
    for (const p of mappings) {
        allowed[id(p[0])] |= 1n << BigInt(id(p[1]));
    }
    for (let i = 0; i < n - m + 1; i++) {
        for (let j = 0; j < m; j++) {
            if ((allowed[id(sub[j])] & (1n << BigInt(id(s[i + j])))) === 0n) {
                break;
            }
            if (j === m - 1) {
                return true;
            }
        }
    }
    return false;
};
```

```TypeScript
function id(c: string): number {
    if ('0' <= c && c <= '9') {
        return c.charCodeAt(0) - '0'.charCodeAt(0);
    }
    if ('A' <= c && c <= 'Z') {
        return c.charCodeAt(0) - 'A'.charCodeAt(0) + 10;
    }
    return c.charCodeAt(0) - 'a'.charCodeAt(0) + 36;
}

function matchReplacement(s: string, sub: string, mappings: string[][]): boolean {
    const n = s.length;
    const m = sub.length;
    const allowed = new Array<bigint>(62);
    for (let i = 0; i < 62; i++) {
        allowed[i] = 1n << BigInt(i);
    }
    for (const p of mappings) {
        allowed[id(p[0])] |= 1n << BigInt(id(p[1]));
    }
    for (let i = 0; i < n - m + 1; i++) {
        for (let j = 0; j < m; j++) {
            if ((allowed[id(sub[j])] & (1n << BigInt(id(s[i + j])))) === 0n) {
                break;
            }
            if (j === m - 1) {
                return true;
            }
        }
    }
    return false;
}
```

```Go
func id(c byte) int {
    if '0' <= c && c <= '9' {
        return int(c - '0')
    }
    if 'A' <= c && c <= 'Z' {
        return int(c - 'A' + 10)
    }
    return int(c - 'a' + 36)
}

func matchReplacement(s string, sub string, mappings [][]byte) bool {
    n := len(s)
    m := len(sub)
    var allowed [62]uint64
    for i := 0; i < 62; i++ {
        allowed[i] = uint64(1) << i
    }
    for _, p := range mappings {
        allowed[id(p[0])] |= uint64(1) << id(p[1])
    }
    for i := 0; i < n-m+1; i++ {
        for j := 0; j < m; j++ {
            if (allowed[id(sub[j])] & (uint64(1) << id(s[i+j]))) == 0 {
                break
            }
            if j == m-1 {
                return true
            }
        }
    }
    return false
}
```

```C
static int id(char c) {
    if ('0' <= c && c <= '9') {
        return c - '0';
    }
    if ('A' <= c && c <= 'Z') {
        return c - 'A' + 10;
    }
    return c - 'a' + 36;
}

bool matchReplacement(char* s, char* sub, char** mappings, int mappingsSize, int* mappingsColSize) {
    (void)mappingsColSize;
    int n = strlen(s);
    int m = strlen(sub);
    uint64_t allowed[62];
    for (int i = 0; i < 62; i++) {
        allowed[i] = UINT64_C(1) << i;
    }
    for (int i = 0; i < mappingsSize; i++) {
        const char* p = mappings[i];
        allowed[id(p[0])] |= UINT64_C(1) << id(p[1]);
    }
    for (int i = 0; i < n - m + 1; i++) {
        for (int j = 0; j < m; j++) {
            if (!(allowed[id(sub[j])] & (UINT64_C(1) << id(s[i + j])))) {
                break;
            }
            if (j == m - 1) {
                return true;
            }
        }
    }
    return false;
}
```

```Rust
impl Solution {
    fn id(c: u8) -> usize {
        if b'0' <= c && c <= b'9' {
            return (c - b'0') as usize;
        }
        if b'A' <= c && c <= b'Z' {
            return (c - b'A' + 10) as usize;
        }
        (c - b'a' + 36) as usize
    }

    pub fn match_replacement(s: String, sub: String, mappings: Vec<Vec<char>>) -> bool {
        let s = s.as_bytes();
        let sub = sub.as_bytes();
        let n = s.len();
        let m = sub.len();
        let mut allowed = [0u64; 62];
        for i in 0..62 {
            allowed[i] = 1u64 << i;
        }
        for p in &mappings {
            allowed[Self::id(p[0] as u8)] |= 1u64 << Self::id(p[1] as u8);
        }
        for i in 0..n - m + 1 {
            for j in 0..m {
                if (allowed[Self::id(sub[j])] & (1u64 << Self::id(s[i + j]))) == 0 {
                    break;
                }
                if j == m - 1 {
                    return true;
                }
            }
        }
        false
    }
}
```

**复杂度分析**

- 时间复杂度：$O(\vert \sum \vert +q+nm)$，其中 $n$ 和 $m$ 分别是 $s$ 和 $sub$ 的长度，$q$ 是 $mappings$ 的长度，$\sum $ 是字符集。初始化位掩码并记录替换关系需要 $O(\vert \sum \vert +q)$ 时间。枚举候选子串时，每个位置的字符编号和位运算均需 $O(1)$ 时间。由于 $\vert \sum \vert =62$，总时间复杂度为 $O(q+nm)$。
- 空间复杂度：$O(\vert \sum \vert )$。每种字符对应一个位掩码，每个位掩码最多使用 $62$ 位。
