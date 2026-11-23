### [检查是否所有 A 都在 B 之前](https://leetcode.cn/problems/check-if-all-as-appears-before-all-bs/solutions/1202021/jian-cha-shi-fou-suo-you-a-du-zai-b-zhi-e7p0q/)

#### 方法一：比较下标

**思路与算法**

我们可以考虑题目中命题的等价命题。

在字符串中**含有** $'a'$ 和 $'b'$ 的情况下「字符串中每个 $'a'$ 都在 $'b'$ 之前」等价于「字符串中 $'a'$ **最后一次**出现的下标在 $'b'$ **第一次**出现的下标之前」。那么对于这种情况，我们可以顺序遍历字符串 $s$，找到 $'a'$ **最后一次**出现的下标 $last_a$ 与 $'b'$ **第一次**出现的下标 $first_b$，并比较这两个下标。如果 $last_a<first_b$，则说明字符串中每个 $'a'$ 都在 $'b'$ 之前，此时我们返回 $true$ 作为答案；反之则不是，我们返回 $false$。

除此之外，字符串 $s$ 还有可能出现不存在 $'a'$ 或 $'b'$ 的情况。假设 $s$ 的长度为 $n$，此时我们只需要将 $last_a$ 的初值设置为**小于**所有合法下标的 $-1$，并将 $first_b$ 的初始下标设置为**大于**所有合法下标的 $n$，即可保证这两种情况均被视为满足条件，且返回 $true$。

**代码**

```C++
class Solution {
public:
    bool checkString(string s) {
        int n = s.size();
        int lasta = -1;   // 'a' 最后一次出现的下标
        int firstb = n;   // 'b' 第一次出现的下标
        for (int i = 0; i < n; ++i) {
            if (s[i] == 'a') {
                lasta = max(lasta, i);
            }
            else {
                firstb = min(firstb, i);
            }
        }
        return lasta < firstb;
    }
};
```

```Python
class Solution:
    def checkString(self, s: str) -> bool:
        n = len(s)
        lasta = -1   # 'a' 最后一次出现的下标
        firstb = n   # 'b' 第一次出现的下标
        for i in range(n):
            if s[i] == 'a':
                lasta = max(lasta, i)
            else:
                firstb = min(firstb, i)
        return lasta < firstb
```

```Java
class Solution {
    public boolean checkString(String s) {
        int n = s.length();
        int lasta = -1;   // 'a' 最后一次出现的下标
        int firstb = n;   // 'b' 第一次出现的下标
        for (int i = 0; i < n; ++i) {
            if (s.charAt(i) == 'a') {
                lasta = Math.max(lasta, i);
            } else {
                firstb = Math.min(firstb, i);
            }
        }
        return lasta < firstb;
    }
}
```

```CSharp
public class Solution {
    public bool CheckString(string s) {
        int n = s.Length;
        int lasta = -1;   // 'a' 最后一次出现的下标
        int firstb = n;   // 'b' 第一次出现的下标
        for (int i = 0; i < n; ++i) {
            if (s[i] == 'a') {
                lasta = Math.Max(lasta, i);
            } else {
                firstb = Math.Min(firstb, i);
            }
        }
        return lasta < firstb;
    }
}
```

```Go
func checkString(s string) bool {
    n := len(s)
    lasta := -1   // 'a' 最后一次出现的下标
    firstb := n   // 'b' 第一次出现的下标
    for i := 0; i < n; i++ {
        if s[i] == 'a' {
            if i > lasta {
                lasta = i
            }
        } else {
            if i < firstb {
                firstb = i
            }
        }
    }
    return lasta < firstb
}
```

```C
bool checkString(char* s) {
    int n = strlen(s);
    int lasta = -1;   // 'a' 最后一次出现的下标
    int firstb = n;   // 'b' 第一次出现的下标
    for (int i = 0; i < n; ++i) {
        if (s[i] == 'a') {
            lasta = lasta > i ? lasta : i;
        } else {
            firstb = firstb < i ? firstb : i;
        }
    }
    return lasta < firstb;
}
```

```JavaScript
var checkString = function(s) {
    const n = s.length;
    let lasta = -1;   // 'a' 最后一次出现的下标
    let firstb = n;   // 'b' 第一次出现的下标
    for (let i = 0; i < n; ++i) {
        if (s[i] === 'a') {
            lasta = Math.max(lasta, i);
        } else {
            firstb = Math.min(firstb, i);
        }
    }
    return lasta < firstb;
};
```

```TypeScript
function digitSum(s: string, k: number): string {
    while (s.length > k) {
        let tmp: string = "";   // 每次操作结束的字符串
        const n: number = s.length;
        for (let i: number = 0; i < n; i += k) {
            let val: number = 0;
            for (let j: number = i; j < Math.min(i + k, n); ++j) {
                val += parseInt(s[j]);
            }
            tmp += val.toString();
        }
        s = tmp;
    }
    return s;
};
```

```Rust
impl Solution {
    pub fn digit_sum(s: String, k: i32) -> String {
        let mut s = s;
        let k = k as usize;
        while s.len() > k {
            let mut tmp = String::new();   // 每次操作结束的字符串
            let n = s.len();
            let chars: Vec<char> = s.chars().collect();
            for i in (0..n).step_by(k) {
                let mut val = 0;
                let end = (i + k).min(n);
                for j in i..end {
                    val += chars[j].to_digit(10).unwrap() as i32;
                }
                tmp.push_str(&val.to_string());
            }
            s = tmp;
        }
        s
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 为 $s$ 的长度。即为遍历维护下标的时间复杂度。
- 空间复杂度：$O(1)$。

#### 方法二：寻找子串

**思路与算法**

我们也可以考虑题目中条件的**否命题**，即「字符串中存在 $'b'$ 在 $'a'$ 之前」。由于字符串仅由 $'a'$ 和 $'b'$ 构成，因此这**等价于**「字符串中存在子字符串 $"ba"$」。

那么我们只需要判断字符串 $s$ 中是否存在子串 $"ba"$，如果存在，则说明并不是每个 $'a'$ 都在 $'b'$ 之前，我们返回 $false$ 作为答案；反之则返回 $true$。

**代码**

```C++
class Solution {
public:
    bool checkString(string s) {
        return s.find("ba") == string::npos;
    }
};
```

```Python
class Solution:
    def checkString(self, s: str) -> bool:
        return s.find("ba") == -1
```

```Java
class Solution {
    public boolean checkString(String s) {
        return !s.contains("ba");
    }
}
```

```CSharp
public class Solution {
    public bool CheckString(string s) {
        return !s.Contains("ba");
    }
}
```

```Go
func checkString(s string) bool {
    return !strings.Contains(s, "ba")
}
```

```C
bool checkString(char* s) {
    return strstr(s, "ba") == NULL;
}
```

```JavaScript
var checkString = function(s) {
    return !s.includes("ba");
};
```

```TypeScript
function checkString(s: string): boolean {
    return !s.includes("ba");
};
```

```Rust
impl Solution {
    pub fn check_string(s: String) -> bool {
        !s.contains("ba")
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 为 $s$ 的长度。即为遍历寻找长度为 $2$ 子串的时间复杂度。
- 空间复杂度：$O(1)$。
