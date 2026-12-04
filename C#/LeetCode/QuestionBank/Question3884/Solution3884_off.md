### [双端字符匹配](https://leetcode.cn/problems/first-matching-character-from-both-ends/solutions/4060275/shuang-duan-zi-fu-pi-pei-by-leetcode-sol-uc3k/)

#### 方法一：遍历

**思路与算法**

题目要求返回最小的下标 $i$，使得 $s[i]==s[n-i-1]$，如果不存在这样的下标，返回 $-1$。我们直接遍历下标 $i$ 即可，只需要判断 $s$ 的左半部分是否存在满足的下标即可，此时遍历下标 $i$ 的取值范围为 $[0,\big\lfloor\dfrac{n}{2}\big\rfloor]$。

**代码**

```C++
class Solution {
public:
    int firstMatchingIndex(string s) {
        int n = s.size();
        for (int i = 0; i <= n / 2; i++) {
            if (s[i] == s[n - 1 - i]) {
                return i;
            }
        }
        return -1;
    }
};
```

```Java
class Solution {
    public int firstMatchingIndex(String s) {
        int n = s.length();
        for (int i = 0; i <= n / 2; i++) {
            if (s.charAt(i) == s.charAt(n - 1 - i)) {
                return i;
            }
        }
        return -1;
    }
}
```

```CSharp
public class Solution {
    public int FirstMatchingIndex(string s) {
        int n = s.Length;
        for (int i = 0; i <= n / 2; i++) {
            if (s[i] == s[n - 1 - i]) {
                return i;
            }
        }
        return -1;
    }
}
```

```Go
func firstMatchingIndex(s string) int {
    n := len(s)
    for i := 0; i <= n/2; i++ {
        if s[i] == s[n-1-i] {
            return i
        }
    }
    return -1
}
```

```Python
class Solution:
    def firstMatchingIndex(self, s: str) -> int:
        n = len(s)
        for i in range(n // 2 + 1):
            if s[i] == s[n - 1 - i]:
                return i
        return -1
```

```C
int firstMatchingIndex(char* s) {
    int n = strlen(s);
    for (int i = 0; i <= n / 2; i++) {
        if (s[i] == s[n - 1 - i]) {
            return i;
        }
    }
    return -1;
}
```

```JavaScript
var firstMatchingIndex = function(s) {
    const n = s.length;
    for (let i = 0; i <= n / 2; i++) {
        if (s[i] === s[n - 1 - i]) {
            return i;
        }
    }
    return -1;
};
```

```TypeScript
function firstMatchingIndex(s: string): number {
    const n = s.length;
    for (let i = 0; i <= n / 2; i++) {
        if (s[i] === s[n - 1 - i]) {
            return i;
        }
    }
    return -1;
}
```

```Rust
impl Solution {
    pub fn first_matching_index(s: String) -> i32 {
        let s = s.as_bytes();
        let n = s.len();
        for i in 0..=n / 2 {
            if s[i] == s[n - 1 - i] {
                return i as i32;
            }
        }
        -1
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是 $s$ 的长度。
- 空间复杂度：$O(1)$。
