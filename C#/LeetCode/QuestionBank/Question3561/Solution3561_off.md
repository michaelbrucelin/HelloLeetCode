### [移除相邻字符](https://leetcode.cn/problems/resulting-string-after-adjacent-removals/solutions/4060157/yi-chu-xiang-lin-zi-fu-by-leetcode-solut-2fvz/)

#### 方法一：栈

本题是经典的邻项消除问题，我们可以使用栈来模拟整个删除过程，在线性时间内得到最终结果，具体请参考示例代码的实现。

本题的消除条件为：两个字符在字母表中连续。

对于两个字符 $c_1$ 和 $c_2$，它们在字母表中的位置之差的绝对值为

$$d=\vert ord(c_1)-ord(c_2)\vert$$

由于字母表是循环的，因此当且仅当

$$d=1 或 d=25$$

时，这两个字符可以一起删除。

更具体地：

- $d=1$：普通的连续字母，例如 `"ab"`、`"ba"`、`"xy"`。
- $d=25$：循环的连续字母，即 `"az"`、`"za"`。

> **为什么可以使用栈解决本题？**
> 我们从左到右遍历字符串，用一个栈维护已经处理过的输入字符串前缀在完成所有删除操作后的结果。
>
> 假设当前遍历到字符 $c$：
>
> - 如果栈不为空且栈顶字符与 $c$ 满足删除条件，那么这两个字符可以删除。
> - 否则，将 $c$ 入栈。
>
> 关键在于：每次只需要检查当前字符与栈顶字符是否可以删除。
>
> - 这是因为栈中的字符已经无法继续删除，即栈内不存在任何可以删除的相邻字符。当新字符 $c$ 加入时，唯一可能产生的新可删除字符对，就是栈顶字符与 $c$。
>     - 如果这两个字符可以删除，那么直接弹出栈顶，相当于删除了这一对字符。删除后，剩余的栈依然满足不存在可删除相邻字符的性质，因此不需要继续检查。
>     - 如果不能删除，那么将 $c$ 入栈，也不会产生新的可删除字符对。
>
> 这样，栈内的元素永远不会存在需要删除的情况，因此也不需要在每次删除后重新扫描整个字符串。

**代码**

```C++
class Solution {
public:
    string resultingString(string s) {
        string st;
        for (char c : s) {
            if (!st.empty()) {
                int d = abs(st.back() - c);
                if (d == 1 || d == 25) {
                    st.pop_back();
                    continue;
                }
            }
            st.push_back(c);
        }
        return st;
    }
};
```

```Python
class Solution:
    def resultingString(self, s: str) -> str:
        st = []
        for c in s:
            if st and abs(ord(st[-1]) - ord(c)) in (1, 25):
                st.pop()
            else:
                st.append(c)
        return ''.join(st)
```

```Java
class Solution {
    public String resultingString(String s) {
        StringBuilder st = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (st.length() > 0) {
                int d = Math.abs(st.charAt(st.length() - 1) - c);
                if (d == 1 || d == 25) {
                    st.deleteCharAt(st.length() - 1);
                    continue;
                }
            }
            st.append(c);
        }
        return st.toString();
    }
}
```

```CSharp
public class Solution {
    public string ResultingString(string s) {
        var st = new System.Text.StringBuilder();
        foreach (char c in s) {
            if (st.Length > 0) {
                int d = System.Math.Abs(st[st.Length - 1] - c);
                if (d == 1 || d == 25) {
                    st.Length -= 1;
                    continue;
                }
            }
            st.Append(c);
        }
        return st.ToString();
    }
}
```

```Go
func resultingString(s string) string {
    st := []byte{}
    for i := 0; i < len(s); i++ {
        c := s[i]
        if len(st) > 0 {
            d := int(st[len(st)-1]) - int(c)
            if d < 0 {
                d = -d
            }
            if d == 1 || d == 25 {
                st = st[:len(st)-1]
                continue
            }
        }
        st = append(st, c)
    }
    return string(st)
}
```

```C
char* resultingString(char* s) {
    int n = strlen(s);
    char* st = (char*)malloc((n + 1) * sizeof(char));
    int top = 0;

    for (int i = 0; i < n; i++) {
        char c = s[i];
        if (top > 0) {
            int d = abs(st[top - 1] - c);
            if (d == 1 || d == 25) {
                top--;
                continue;
            }
        }
        st[top++] = c;
    }
    st[top] = '\0';
    return st;
}
```

```JavaScript
var resultingString = function(s) {
    const st = [];
    for (const c of s) {
        if (st.length > 0) {
            const d = Math.abs(st[st.length - 1].charCodeAt(0) - c.charCodeAt(0));
            if (d === 1 || d === 25) {
                st.pop();
                continue;
            }
        }
        st.push(c);
    }
    return st.join('');
};
```

```TypeScript
function resultingString(s: string): string {
    const st: string[] = [];
    for (const c of s) {
        if (st.length > 0) {
            const d = Math.abs(st[st.length - 1].charCodeAt(0) - c.charCodeAt(0));
            if (d === 1 || d === 25) {
                st.pop();
                continue;
            }
        }
        st.push(c);
    }
    return st.join('');
}
```

```Rust
impl Solution {
    pub fn resulting_string(s: String) -> String {
        let mut st: Vec<u8> = Vec::new();
        for c in s.bytes() {
            if let Some(&last) = st.last() {
                let d = (last as i32 - c as i32).abs();
                if d == 1 || d == 25 {
                    st.pop();
                    continue;
                }
            }
            st.push(c);
        }
        String::from_utf8(st).unwrap()
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，每个字符最多入栈和出栈一次。
- 空间复杂度：$O(n)$，最坏情况下所有字符都保留在栈中。
