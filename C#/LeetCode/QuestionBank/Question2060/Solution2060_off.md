同源字符串检测

#### 方法一：动态规划

**思路与算法**

我们可以使用动态规划来解决本题。

记 $f[i][j][which][rest]$ 表示是否存在一种解码方案，使得字符串 $s_1$ 的第 $0,1,\dots ,i$ 个字符可以与 $s_2$ 的第 $0,1,\dots ,j$ 个字符相匹配，并且：

- 如果 $which=0$，那么字符串 $s_1$ 还多出了 $rest$ 个任意字符；
- 如果 $which=1$，那么字符串 $s_2$ 还多出了 $rest$ 个任意字符。

这里的任意字符指的是：当遇到字符串中的数字时，我们先将对应的数量存下来，便于进行后续的匹配。

在进行状态转移时，我们可以考虑 $which=0$ 时的若干种情况：

- 如果 $rest=0$ 并且 $s_1[i+1]$ 和 $s_2[j+1]$ 都是字母，那么必须有 $s_1[i+1]=s_2[j+1]$，即：

$$f[i][j][0][0]\rightarrow f[i+1][j+1][0][0],s_1[i+1]=s_2[j+1]$$

- 如果 $s_2[j+1]$ 是字母（但 $rest=0$ 和 $s_2[j+1]$ 是字母不同时满足），那么需要分 $rest\ge 1$ 和 $rest=0$ 两种情况进行讨论：
    - 如果 $rest\ge 1$，那么 $s_2[j+1]$ 会消耗一个 $s_1$ 多出的任意字符，即：
    $$f[i][j][0][rest]\rightarrow f[i][j+1][0][rest-1]$$
    - 如果 $rest=0$，那么 $s_2[j+1]$ 需要未来 $s_1$ 的一个任意字符去匹配，即：
    $$f[i][j][0][0]\rightarrow f[i][j+1][1][0]$$
- 如果 $s_2[j+1]$ 是数字，那么我们取出 $s_2[j+1]$ 到 $s_2[j+k]$ 所表示的数（根据题目描述，$1\le k\le 3$），记为 $x$，那么需要分 $rest\ge x$ 和 $rest<x$ 两种情况进行讨论：
    - 如果 $rest\ge x$，那么 $s_2[j+1]$ 到 $s_2[j+k]$ 会消耗 $x$ 个多出的任意字符，即：
    $$f[i][j][0][rest]\rightarrow f[i][j+k+1][0][rest-x]$$
    - 如果 $rest<x$，那么在消耗完 $x$ 个多出的任意字符后，$s_2[j+1]$ 到 $s_2[j+k]$ 还需要未来 $s_1$ 的 $x-rest$ 个任意字符去匹配，即：
    $$f[i][j][0][rest]\rightarrow f[i][j+k+1][1][x-rest]$$
- 如果 $j=\vert s_2\vert -1$，即 $s_2$ 中的所有字符均已解码完成，那么 $rest$ 必须为 $0$ 并且 $i=\vert s_1\vert -1$，否则 $s_1$ 中剩余的每一个字符至少能解码出一个字符，$s_1$ 和 $s_2$ 就不可能匹配了，即：
    $$f[i][\vert s_2\vert -1][0][rest]=\begin{cases}True, & i=\vert s_1\vert -1 and rest=0 \\ False, & otherwise\end{cases}$$

我们发现，当 $which=0$ 时，除了 $s_1[i+1]$ 和 $s_2[j+1]$ 均为字母的情况外，我们只会在字符串 $s_2$ 中选择从位置 $j+1$ 开始的若干字符进行匹配，而暂不考虑 $s_1$。这样做的好处在于，我们总是选择「当前解码长度较小的字符串」，由于连续的数字最多可以对应 $999$ 个字符，那么 $rest$ 的值也永远不会超过 $999$。

当 $which=1$ 时，我们考虑的若干种情况是类似的。

**细节**

我们可以根据上述状态转移方程编写自顶向下的记忆化搜索的代码，从初始状态 $f[-1][-1][0][0]$ 开始搜索，比普通的动态规划更加直观。由于大部分语言中并不能将负数 $-1$ 作为数组的索引，因此下面的代码中将 $i$ 和 $j$ 对应的索引全部增加 $1$。

**代码**

```C++
class Solution {
private:
    int f[41][41][2][1000];

public:
    bool possiblyEquals(string s1, string s2) {
        memset(f, -1, sizeof(f));
        int m = s1.size(), n = s2.size();

        function<bool(int, int, int, int)> dfs = [&](int i, int j, int which, int rest) -> bool {
            // 记忆化
            if (f[i][j][which][rest] != -1) {
                return f[i][j][which][rest];
            }

            if (which == 0) {
                if (j == n) {
                    return f[i][j][which][rest] = (i == m && !rest);
                }
                else if (isalpha(s2[j])) {
                    if (!rest && i != m && isalpha(s1[i])) {
                        return f[i][j][which][rest] = (s1[i] == s2[j] ? dfs(i + 1, j + 1, 0, 0) : false);
                    }
                    else {
                        return f[i][j][which][rest] = (rest >= 1 ? dfs(i, j + 1, 0, rest - 1) : dfs(i, j + 1, 1, 1));
                    }
                }
                else {
                    int x = 0, k = j;
                    while (k < n && isdigit(s2[k])) {
                        x = x * 10 + (s2[k] - '0');
                        if ((rest >= x && dfs(i, k + 1, 0, rest - x)) || (rest < x && dfs(i, k + 1, 1, x - rest))) {
                            return f[i][j][which][rest] = true;
                        }
                        ++k;
                    }
                    return f[i][j][which][rest] = false;
                }
            }
            else {
                if (i == m) {
                    return f[i][j][which][rest] = (j == n && !rest);
                }
                else if (isalpha(s1[i])) {
                    if (!rest && j != n && isalpha(s2[j])) {
                        return f[i][j][which][rest] = (s1[i] == s2[j] ? dfs(i + 1, j + 1, 0, 0) : false);
                    }
                    else {
                        return f[i][j][which][rest] = (rest >= 1 ? dfs(i + 1, j, 1, rest - 1) : dfs(i + 1, j, 0, 1));
                    }
                }
                else {
                    int x = 0, k = i;
                    while (k < m && isdigit(s1[k])) {
                        x = x * 10 + (s1[k] - '0');
                        if ((rest >= x && dfs(k + 1, j, 1, rest - x)) || (rest < x && dfs(k + 1, j, 0, x - rest))) {
                            return f[i][j][which][rest] = true;
                        }
                        ++k;
                    }
                    return f[i][j][which][rest] = false;
                }
            }
        };

        return dfs(0, 0, 0, 0);
    }
};
```

```Python
class Solution:
    def possiblyEquals(self, s1: str, s2: str) -> bool:
        m, n = len(s1), len(s2)

        @cache
        def dfs(i: int, j: int, which: int, rest: int) -> bool:
            if which == 0:
                if j == n:
                    return i == m and rest == 0
                elif s2[j].isalpha():
                    if rest == 0 and i != m and s1[i].isalpha():
                        return (dfs(i + 1, j + 1, 0, 0) if s1[i] == s2[j] else False)
                    else:
                        return (dfs(i, j + 1, 0, rest - 1) if rest >= 1 else dfs(i, j + 1, 1, 1))
                else:
                    x, k = 0, j
                    while k < n and s2[k].isdigit():
                        x = x * 10 + int(s2[k])
                        if (rest >= x and dfs(i, k + 1, 0, rest - x)) or (rest < x and dfs(i, k + 1, 1, x - rest)):
                            return True
                        k += 1
                    return False
            else:
                if i == m:
                    return j == n and rest == 0
                elif s1[i].isalpha():
                    if rest == 0 and j != n and s2[j].isalpha():
                        return (dfs(i + 1, j + 1, 0, 0) if s1[i] == s2[j] else False)
                    else:
                        return (dfs(i + 1, j, 1, rest - 1) if rest >= 1 else dfs(i + 1, j, 0, 1))
                else:
                    x, k = 0, i
                    while k < m and s1[k].isdigit():
                        x = x * 10 + int(s1[k])
                        if (rest >= x and dfs(k + 1, j, 1, rest - x)) or (rest < x and dfs(k + 1, j, 0, x - rest)):
                            return True
                        k += 1
                    return False

        ans = dfs(0, 0, 0, 0)
        dfs.cache_clear()
        return ans
```

```Java
class Solution {
    private int[][][][] f;

    public boolean possiblyEquals(String s1, String s2) {
        int m = s1.length(), n = s2.length();
        f = new int[m + 1][n + 1][2][1000];
        for (int i = 0; i <= m; i++) {
            for (int j = 0; j <= n; j++) {
                for (int k = 0; k < 2; k++) {
                    Arrays.fill(f[i][j][k], -1);
                }
            }
        }
        return dfs(0, 0, 0, 0, s1, s2);
    }

    private boolean dfs(int i, int j, int which, int rest, String s1, String s2) {
        int m = s1.length(), n = s2.length();

        if (f[i][j][which][rest] != -1) {
            return f[i][j][which][rest] == 1;
        }

        boolean result = false;

        if (which == 0) {
            if (j == n) {
                result = (i == m && rest == 0);
            } else if (Character.isLetter(s2.charAt(j))) {
                if (rest == 0 && i != m && Character.isLetter(s1.charAt(i))) {
                    result = (s1.charAt(i) == s2.charAt(j) ? dfs(i + 1, j + 1, 0, 0, s1, s2) : false);
                } else {
                    result = (rest >= 1 ? dfs(i, j + 1, 0, rest - 1, s1, s2) : dfs(i, j + 1, 1, 1, s1, s2));
                }
            } else {
                int x = 0, k = j;
                while (k < n && Character.isDigit(s2.charAt(k))) {
                    x = x * 10 + (s2.charAt(k) - '0');
                    if ((rest >= x && dfs(i, k + 1, 0, rest - x, s1, s2)) ||
                        (rest < x && dfs(i, k + 1, 1, x - rest, s1, s2))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        } else {
            if (i == m) {
                result = (j == n && rest == 0);
            } else if (Character.isLetter(s1.charAt(i))) {
                if (rest == 0 && j != n && Character.isLetter(s2.charAt(j))) {
                    result = (s1.charAt(i) == s2.charAt(j) ? dfs(i + 1, j + 1, 0, 0, s1, s2) : false);
                } else {
                    result = (rest >= 1 ? dfs(i + 1, j, 1, rest - 1, s1, s2) : dfs(i + 1, j, 0, 1, s1, s2));
                }
            } else {
                int x = 0, k = i;
                while (k < m && Character.isDigit(s1.charAt(k))) {
                    x = x * 10 + (s1.charAt(k) - '0');
                    if ((rest >= x && dfs(k + 1, j, 1, rest - x, s1, s2)) ||
                        (rest < x && dfs(k + 1, j, 0, x - rest, s1, s2))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        }

        f[i][j][which][rest] = result ? 1 : 0;
        return result;
    }
}
```

```CSharp
public class Solution {
    private int[,,,] f;

    public bool PossiblyEquals(string s1, string s2) {
        int m = s1.Length, n = s2.Length;
        f = new int[m + 1, n + 1, 2, 1000];
        for (int i = 0; i <= m; i++) {
            for (int j = 0; j <= n; j++) {
                for (int k = 0; k < 2; k++) {
                    for (int l = 0; l < 1000; l++) {
                        f[i, j, k, l] = -1;
                    }
                }
            }
        }
        return Dfs(0, 0, 0, 0, s1, s2);
    }

    private bool Dfs(int i, int j, int which, int rest, string s1, string s2) {
        int m = s1.Length, n = s2.Length;

        if (f[i, j, which, rest] != -1) {
            return f[i, j, which, rest] == 1;
        }

        bool result = false;

        if (which == 0) {
            if (j == n) {
                result = (i == m && rest == 0);
            } else if (char.IsLetter(s2[j])) {
                if (rest == 0 && i != m && char.IsLetter(s1[i])) {
                    result = (s1[i] == s2[j] ? Dfs(i + 1, j + 1, 0, 0, s1, s2) : false);
                } else {
                    result = (rest >= 1 ? Dfs(i, j + 1, 0, rest - 1, s1, s2) : Dfs(i, j + 1, 1, 1, s1, s2));
                }
            } else {
                int x = 0, k = j;
                while (k < n && char.IsDigit(s2[k])) {
                    x = x * 10 + (s2[k] - '0');
                    if ((rest >= x && Dfs(i, k + 1, 0, rest - x, s1, s2)) ||
                        (rest < x && Dfs(i, k + 1, 1, x - rest, s1, s2))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        } else {
            if (i == m) {
                result = (j == n && rest == 0);
            } else if (char.IsLetter(s1[i])) {
                if (rest == 0 && j != n && char.IsLetter(s2[j])) {
                    result = (s1[i] == s2[j] ? Dfs(i + 1, j + 1, 0, 0, s1, s2) : false);
                } else {
                    result = (rest >= 1 ? Dfs(i + 1, j, 1, rest - 1, s1, s2) : Dfs(i + 1, j, 0, 1, s1, s2));
                }
            } else {
                int x = 0, k = i;
                while (k < m && char.IsDigit(s1[k])) {
                    x = x * 10 + (s1[k] - '0');
                    if ((rest >= x && Dfs(k + 1, j, 1, rest - x, s1, s2)) ||
                        (rest < x && Dfs(k + 1, j, 0, x - rest, s1, s2))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        }

        f[i, j, which, rest] = result ? 1 : 0;
        return result;
    }
}
```

```Go
func possiblyEquals(s1 string, s2 string) bool {
    m, n := len(s1), len(s2)
    f := make([][][][]int, m+1)
    for i := range f {
        f[i] = make([][][]int, n+1)
        for j := range f[i] {
            f[i][j] = make([][]int, 2)
            for k := range f[i][j] {
                f[i][j][k] = make([]int, 1000)
                for l := range f[i][j][k] {
                    f[i][j][k][l] = -1
                }
            }
        }
    }

    var dfs func(i, j, which, rest int) bool
    dfs = func(i, j, which, rest int) bool {
        if f[i][j][which][rest] != -1 {
            return f[i][j][which][rest] == 1
        }

        result := false

        if which == 0 {
            if j == n {
                result = (i == m && rest == 0)
            } else if isLetter(s2[j]) {
                if rest == 0 && i != m && isLetter(s1[i]) {
                    if s1[i] == s2[j] {
                        result = dfs(i+1, j+1, 0, 0)
                    }
                } else {
                    if rest >= 1 {
                        result = dfs(i, j+1, 0, rest-1)
                    } else {
                        result = dfs(i, j+1, 1, 1)
                    }
                }
            } else {
                x, k := 0, j
                for k < n && isDigit(s2[k]) {
                    x = x*10 + int(s2[k]-'0')
                    if (rest >= x && dfs(i, k+1, 0, rest-x)) || (rest < x && dfs(i, k+1, 1, x-rest)) {
                        result = true
                        break
                    }
                    k++
                }
            }
        } else {
            if i == m {
                result = (j == n && rest == 0)
            } else if isLetter(s1[i]) {
                if rest == 0 && j != n && isLetter(s2[j]) {
                    if s1[i] == s2[j] {
                        result = dfs(i+1, j+1, 0, 0)
                    }
                } else {
                    if rest >= 1 {
                        result = dfs(i+1, j, 1, rest-1)
                    } else {
                        result = dfs(i+1, j, 0, 1)
                    }
                }
            } else {
                x, k := 0, i
                for k < m && isDigit(s1[k]) {
                    x = x*10 + int(s1[k]-'0')
                    if (rest >= x && dfs(k+1, j, 1, rest-x)) || (rest < x && dfs(k+1, j, 0, x-rest)) {
                        result = true
                        break
                    }
                    k++
                }
            }
        }

        if result {
            f[i][j][which][rest] = 1
        } else {
            f[i][j][which][rest] = 0
        }
        return result
    }

    return dfs(0, 0, 0, 0)
}

func isLetter(c byte) bool {
    return c >= 'a' && c <= 'z'
}

func isDigit(c byte) bool {
    return c >= '0' && c <= '9'
}
```

```C
int f[41][41][2][1000];

bool isLetter(char c) {
    return c >= 'a' && c <= 'z';
}

bool isDigit(char c) {
    return c >= '0' && c <= '9';
}

bool dfs(int i, int j, int which, int rest, char* s1, char* s2, int m, int n) {
    if (f[i][j][which][rest] != -1) {
        return f[i][j][which][rest];
    }

    bool result = false;

    if (which == 0) {
        if (j == n) {
            result = (i == m && rest == 0);
        } else if (isLetter(s2[j])) {
            if (rest == 0 && i != m && isLetter(s1[i])) {
                result = (s1[i] == s2[j] ? dfs(i + 1, j + 1, 0, 0, s1, s2, m, n) : false);
            } else {
                result = (rest >= 1 ? dfs(i, j + 1, 0, rest - 1, s1, s2, m, n) : dfs(i, j + 1, 1, 1, s1, s2, m, n));
            }
        } else {
            int x = 0, k = j;
            while (k < n && isDigit(s2[k])) {
                x = x * 10 + (s2[k] - '0');
                if ((rest >= x && dfs(i, k + 1, 0, rest - x, s1, s2, m, n)) ||
                    (rest < x && dfs(i, k + 1, 1, x - rest, s1, s2, m, n))) {
                    result = true;
                    break;
                }
                k++;
            }
        }
    } else {
        if (i == m) {
            result = (j == n && rest == 0);
        } else if (isLetter(s1[i])) {
            if (rest == 0 && j != n && isLetter(s2[j])) {
                result = (s1[i] == s2[j] ? dfs(i + 1, j + 1, 0, 0, s1, s2, m, n) : false);
            } else {
                result = (rest >= 1 ? dfs(i + 1, j, 1, rest - 1, s1, s2, m, n) : dfs(i + 1, j, 0, 1, s1, s2, m, n));
            }
        } else {
            int x = 0, k = i;
            while (k < m && isDigit(s1[k])) {
                x = x * 10 + (s1[k] - '0');
                if ((rest >= x && dfs(k + 1, j, 1, rest - x, s1, s2, m, n)) ||
                    (rest < x && dfs(k + 1, j, 0, x - rest, s1, s2, m, n))) {
                    result = true;
                    break;
                }
                k++;
            }
        }
    }

    f[i][j][which][rest] = result;
    return result;
}

bool possiblyEquals(char * s1, char * s2) {
    memset(f, -1, sizeof(f));
    int m = strlen(s1), n = strlen(s2);
    return dfs(0, 0, 0, 0, s1, s2, m, n);
}
```

```JavaScript
var possiblyEquals = function(s1, s2) {
    const m = s1.length, n = s2.length;
    const f = new Int8Array((m + 1) * (n + 1) * 2 * 1000).fill(-1);

    const isLetter = (c) => c >= 'a' && c <= 'z';
    const isDigit = (c) => c >= '0' && c <= '9';

    const getIndex = (i, j, which, rest) => {
        return i * (n + 1) * 2 * 1000 + j * 2 * 1000 + which * 1000 + rest;
    };

    const dfs = (i, j, which, rest) => {
        const idx = getIndex(i, j, which, rest);
        if (f[idx] !== -1) {
            return f[idx] === 1;
        }

        let result = false;

        if (which === 0) {
            if (j === n) {
                result = (i === m && rest === 0);
            } else if (isLetter(s2[j])) {
                if (rest === 0 && i !== m && isLetter(s1[i])) {
                    result = s1[i] === s2[j] ? dfs(i + 1, j + 1, 0, 0) : false;
                } else {
                    result = rest >= 1 ? dfs(i, j + 1, 0, rest - 1) : dfs(i, j + 1, 1, 1);
                }
            } else {
                let x = 0, k = j;
                while (k < n && isDigit(s2[k])) {
                    x = x * 10 + (s2[k] - '0');
                    if ((rest >= x && dfs(i, k + 1, 0, rest - x)) ||
                        (rest < x && dfs(i, k + 1, 1, x - rest))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        } else {
            if (i === m) {
                result = (j === n && rest === 0);
            } else if (isLetter(s1[i])) {
                if (rest === 0 && j !== n && isLetter(s2[j])) {
                    result = s1[i] === s2[j] ? dfs(i + 1, j + 1, 0, 0) : false;
                } else {
                    result = rest >= 1 ? dfs(i + 1, j, 1, rest - 1) : dfs(i + 1, j, 0, 1);
                }
            } else {
                let x = 0, k = i;
                while (k < m && isDigit(s1[k])) {
                    x = x * 10 + (s1[k] - '0');
                    if ((rest >= x && dfs(k + 1, j, 1, rest - x)) ||
                        (rest < x && dfs(k + 1, j, 0, x - rest))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        }

        f[idx] = result ? 1 : 0;
        return result;
    };

    return dfs(0, 0, 0, 0);
};
```

```TypeScript
function possiblyEquals(s1: string, s2: string): boolean {
    const m = s1.length, n = s2.length;
    const f = new Int8Array((m + 1) * (n + 1) * 2 * 1000).fill(-1);

    const isLetter = (c: string): boolean => c >= 'a' && c <= 'z';
    const isDigit = (c: string): boolean => c >= '0' && c <= '9';

    const getIndex = (i: number, j: number, which: number, rest: number): number => {
        return i * (n + 1) * 2 * 1000 + j * 2 * 1000 + which * 1000 + rest;
    };

    const dfs = (i: number, j: number, which: number, rest: number): boolean => {
        const idx = getIndex(i, j, which, rest);
        if (f[idx] !== -1) {
            return f[idx] === 1;
        }

        let result = false;

        if (which === 0) {
            if (j === n) {
                result = (i === m && rest === 0);
            } else if (isLetter(s2[j])) {
                if (rest === 0 && i !== m && isLetter(s1[i])) {
                    result = s1[i] === s2[j] ? dfs(i + 1, j + 1, 0, 0) : false;
                } else {
                    result = rest >= 1 ? dfs(i, j + 1, 0, rest - 1) : dfs(i, j + 1, 1, 1);
                }
            } else {
                let x = 0, k = j;
                while (k < n && isDigit(s2[k])) {
                    x = x * 10 + (s2[k].charCodeAt(0) - 48);
                    if ((rest >= x && dfs(i, k + 1, 0, rest - x)) ||
                        (rest < x && dfs(i, k + 1, 1, x - rest))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        } else {
            if (i === m) {
                result = (j === n && rest === 0);
            } else if (isLetter(s1[i])) {
                if (rest === 0 && j !== n && isLetter(s2[j])) {
                    result = s1[i] === s2[j] ? dfs(i + 1, j + 1, 0, 0) : false;
                } else {
                    result = rest >= 1 ? dfs(i + 1, j, 1, rest - 1) : dfs(i + 1, j, 0, 1);
                }
            } else {
                let x = 0, k = i;
                while (k < m && isDigit(s1[k])) {
                    x = x * 10 + (s1[k].charCodeAt(0) - 48);
                    if ((rest >= x && dfs(k + 1, j, 1, rest - x)) ||
                        (rest < x && dfs(k + 1, j, 0, x - rest))) {
                        result = true;
                        break;
                    }
                    k++;
                }
            }
        }

        f[idx] = result ? 1 : 0;
        return result;
    };

    return dfs(0, 0, 0, 0);
}
```

```Rust
impl Solution {
    pub fn possibly_equals(s1: String, s2: String) -> bool {
        let s1: Vec<char> = s1.chars().collect();
        let s2: Vec<char> = s2.chars().collect();
        let m = s1.len();
        let n = s2.len();
        let mut f = vec![vec![vec![vec![-1; 1000]; 2]; n + 1]; m + 1];

        fn is_letter(c: char) -> bool {
            c >= 'a' && c <= 'z'
        }

        fn is_digit(c: char) -> bool {
            c >= '0' && c <= '9'
        }

        fn dfs(i: usize, j: usize, which: usize, rest: usize,
               s1: &Vec<char>, s2: &Vec<char>,
               f: &mut Vec<Vec<Vec<Vec<i32>>>>) -> bool {
            let m = s1.len();
            let n = s2.len();

            if f[i][j][which][rest] != -1 {
                return f[i][j][which][rest] == 1;
            }

            let mut result = false;

            if which == 0 {
                if j == n {
                    result = i == m && rest == 0;
                } else if is_letter(s2[j]) {
                    if rest == 0 && i != m && is_letter(s1[i]) {
                        result = if s1[i] == s2[j] {
                            dfs(i + 1, j + 1, 0, 0, s1, s2, f)
                        } else {
                            false
                        };
                    } else {
                        result = if rest >= 1 {
                            dfs(i, j + 1, 0, rest - 1, s1, s2, f)
                        } else {
                            dfs(i, j + 1, 1, 1, s1, s2, f)
                        };
                    }
                } else {
                    let mut x = 0;
                    let mut k = j;
                    while k < n && is_digit(s2[k]) {
                        x = x * 10 + (s2[k] as usize - '0' as usize);
                        if (rest >= x && dfs(i, k + 1, 0, rest - x, s1, s2, f)) ||
                           (rest < x && dfs(i, k + 1, 1, x - rest, s1, s2, f)) {
                            result = true;
                            break;
                        }
                        k += 1;
                    }
                }
            } else {
                if i == m {
                    result = j == n && rest == 0;
                } else if is_letter(s1[i]) {
                    if rest == 0 && j != n && is_letter(s2[j]) {
                        result = if s1[i] == s2[j] {
                            dfs(i + 1, j + 1, 0, 0, s1, s2, f)
                        } else {
                            false
                        };
                    } else {
                        result = if rest >= 1 {
                            dfs(i + 1, j, 1, rest - 1, s1, s2, f)
                        } else {
                            dfs(i + 1, j, 0, 1, s1, s2, f)
                        };
                    }
                } else {
                    let mut x = 0;
                    let mut k = i;
                    while k < m && is_digit(s1[k]) {
                        x = x * 10 + (s1[k] as usize - '0' as usize);
                        if (rest >= x && dfs(k + 1, j, 1, rest - x, s1, s2, f)) ||
                           (rest < x && dfs(k + 1, j, 0, x - rest, s1, s2, f)) {
                            result = true;
                            break;
                        }
                        k += 1;
                    }
                }
            }

            f[i][j][which][rest] = if result { 1 } else { 0 };
            result
        }

        dfs(0, 0, 0, 0, &s1, &s2, &mut f)
    }
}
```

**复杂度分析**

- 时间复杂度：$O(mnd\cdot 10^d)$，其中 $m$ 是字符串 $s_1$ 的长度，$n$ 是字符串 $s_2$ 的长度，$d$ 是连续数字的最大位数，本题中 $d=3$。动态规划中的状态一共有 $i,j,which,rest$ 四个维度，它们的范围分别为 $O(m),O(n),O(1),O(10^d)$，而每个状态 $f[i][j][which][rest]$ 需要 $O(d)$ 的时间进行计算，因此总时间复杂度为 $O(mnd\cdot 10^d)$。
- 空间复杂度：$O(mn\cdot 10^d)$，记为动态规划中存储所有状态 $f$ 需要的空间。
