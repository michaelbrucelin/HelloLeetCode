### [将所有数字用字符替换](https://leetcode.cn/problems/replace-all-digits-with-characters/solutions/754912/jiang-suo-you-shu-zi-yong-zi-fu-ti-huan-r77zx/)

#### 方法一：模拟

**思路与算法**

我们以两个字符为一组对字符串按要求进行修改即可。

对于 C++，我们直接在 $s$ 上进行修改即可。

对于 Python，由于我们无法直接修改字符串，因此需要引入辅助数组 $arr$，并在辅助数组上进行相应操作，最终转化回字符串。

**代码**

```C++
class Solution {
public:
    string replaceDigits(string s) {
        int n = s.size();
        for (int i = 1; i < n; i += 2){
            s[i] = s[i-1] + (s[i] - '0');
        }
        return s;
    }
};
```

```Python
class Solution:
    def replaceDigits(self, s: str) -> str:
        n = len(s)
        arr = list(s)
        for i in range(1, n, 2):
            arr[i] = chr(ord(arr[i-1]) + int(arr[i]))
        return "".join(arr)
```

```Java
class Solution {
    public String replaceDigits(String s) {
        char[] arr = s.toCharArray();
        for (int i = 1; i < arr.length; i += 2) {
            arr[i] = (char)(arr[i-1] + (arr[i] - '0'));
        }
        return new String(arr);
    }
}
```

```CSharp
public class Solution {
    public string ReplaceDigits(string s) {
        char[] arr = s.ToCharArray();
        for (int i = 1; i < arr.Length; i += 2) {
            arr[i] = (char)(arr[i-1] + (arr[i] - '0'));
        }
        return new string(arr);
    }
}
```

```Go
func replaceDigits(s string) string {
    b := []byte(s)
    for i := 1; i < len(b); i += 2 {
        b[i] = b[i-1] + (b[i] - '0')
    }
    return string(b)
}
```

```C
char * replaceDigits(char * s) {
    int n = strlen(s);
    for (int i = 1; i < n; i += 2) {
        s[i] = s[i-1] + (s[i] - '0');
    }
    return s;
}
```

```JavaScript
var replaceDigits = function(s) {
    const arr = s.split('');
    for (let i = 1; i < arr.length; i += 2) {
        arr[i] = String.fromCharCode(arr[i-1].charCodeAt(0) + (arr[i].charCodeAt(0) - '0'.charCodeAt(0)));
    }
    return arr.join('');
};
```

```TypeScript
function replaceDigits(s: string): string {
    const arr = s.split('');
    for (let i = 1; i < arr.length; i += 2) {
        arr[i] = String.fromCharCode(arr[i-1].charCodeAt(0) + (arr[i].charCodeAt(0) - 48));
    }
    return arr.join('');
}
```

```Rust
impl Solution {
    pub fn replace_digits(s: String) -> String {
        let mut chars: Vec<char> = s.chars().collect();
        for i in (1..chars.len()).step_by(2) {
            let prev = chars[i-1] as u8;
            let digit = chars[i] as u8 - b'0';
            chars[i] = (prev + digit) as char;
        }
        chars.into_iter().collect()
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 为字符串的长度。我们对字符串进行了常数次数的遍历操作，单次遍历操作的时间复杂度为 $O(n)$。
- 空间复杂度：这里由于 $Python$ 中无法修改字符串，因此不同语言的代码实现有一定区别。对应的空间复杂度也有所区别。
    - C++ 代码：$O(1)$，我们直接对原字符串进行修改。
    - Python 代码：$O(n)$，即为辅助数组 $arr$ 的空间开销。
