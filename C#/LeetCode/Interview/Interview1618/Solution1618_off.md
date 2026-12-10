### [模式匹配](https://leetcode.cn/problems/pattern-matching-lcci/solutions/298105/mo-shi-pi-pei-by-leetcode-solution/?envType=problem-list-v2&envId=04xjKEs9)

#### 前言

本题的算法实现不难，但是细节较多。题目中给出的 $pattern$ 和 $value$ 的长度可以为 $0$，因此需要充分考虑边界情况。

#### 方法一：枚举

**思路与算法**

我们设 $pattern$ 的长度为 $\ell_p$，value 的长度为 $\ell_v$。根据题目描述，我们需要给字母 $a$ 和 $b$ 分配不同的字符串值（可以为空字符串），使得将 $pattern$ 中的字母替换成对应的字符串后，结果与 $value$ 相同。

在分配字符串之前，我们不妨先分配 $a$ 和 $b$ 对应字符串的长度。如果确定了长度，那么我们只要将 $value$ 按照 $pattern$ 中出现字母的顺序，划分成 $\ell_p$ 个子串，并判断其中 $a$ 对应的子串是否相同，以及 $b$ 对应的子串是否相同即可。具体地，假设 $pattern$ 中出现了 $c_a$ 个 $a$ 以及 $\ell_p-c_a$ 个 $b$，并且 $a$ 和 $b$ 对应字符串的长度分别为 $\ell_a$ 和 $\ell_b$，那么必须要满足：

$$c_a\times \ell_a+(\ell_p-c_a)\times \ell_b=\ell_v$$

其中 $c_a$ 是已知的常量，$\ell_a$ 和 $\ell_b$ 是未知数。这是一个二元一次方程，可能无解、有唯一解或者无数解。然而我们需要的仅仅是**自然数解**，也就是 $\ell_a$ 和 $\ell_b$ 都大于等于 $0$ 的解，因此我们可以直接枚举 $\ell_a$ 的值，它必须是 $[0,\dfrac{\ell_v}{c_a}]$ 之间的自然数，否则 $\ell_b$ 就不会大于等于 $0$ 了。在枚举 $\ell_a$ 之后，我们将其带入等式并解出 $\ell_b$。如果 $\ell_b$ 是整数，我们就枚举了一组 $a$ 和 $b$ 的可能长度。

在枚举了长度之后，我们就可以根据 $pattern$ 来将 $value$ 划分成 $\ell_p$ 个子串。具体地，我们遍历 $pattern$，并用一个指针 $pos$ 来帮助我们进行划分。当我们遍历到一个 $a$ 时，我们取出从 $pos$ 开始，长度为 $\ell_a$ 的子串。如果这是我们第一次遇到字母 $a$，我们就得到了 $a$ 应该对应的子串；否则，我们将取出的子串与 $a$ 应该对应的子串进行比较，如果不相同，说明模式匹配失败。

同理，当我们遍历到一个 $b$ 时，我们取出从 $pos$ 开始，长度为 $\ell_b$ 的子串，根据是否第一次遇到字母 $b$ 来进行比较。在比较结束后，我们将 $pos$ 向后移动，进行下一个字母的匹配。

在遍历完成之后，如果匹配没有失败，我们还需要判断一下 $a$ 和 $b$ 是否对应了不同的子串。只有它们对应的子串不同时，才是一种满足题目要求的模式匹配。

**细节**

上面的算法看上去不是很复杂：我们只需要用一重循环枚举 $\ell_a$，计算出 $\ell_b$，再用一重循环遍历 $pattern$ 以及移动 $pos$ 即可。但就像我们在「前言」部分所说的，本题有非常多的细节需要考虑。

我们回到二元一次方程：

$$c_a\times \ell_a+(\ell_p-c_a)\times \ell_b=\ell_v$$

如果我们枚举 $\ell_a$，那么必须要求 $c_a\ne 0$，因为在 $c_a=0$ 的情况下，原方程如果有解，那么一定有无数解（因为 $\ell_a$ 可以取任意值）。因此如果 $c_a=0$，我们就必须枚举 $\ell_b$。这无疑增加了编码的复杂度，因为需要根据 $c_a$ 的值选择对 $\ell_a$ 或 $\ell_b$ 进行枚举，失去了统一性。并且，如果 $\ell_p-c_a$ 也为 $0$，那么我们连 $\ell_b$ 都无法枚举。

因此，我们必须梳理一下判断的逻辑：

1. 如果 $pattern$ 为空，那么只有在 $value$ 也为空时，它们才能匹配；
2. 如果 $value$ 为空，那么如果 $pattern$ 也为空，就和第一条的情况相同；如果 $pattern$ 中只出现了一种字母，我们可以令该字母为空，另一没有出现的字母为任意非空串，就可以正确匹配；如果 $pattern$ 中出现了两种字母，那么就无法正确匹配，因为这两种字母都必须为空串，而题目描述中规定它们不能表示相同的字符串；
3. 如果 $pattern$ 和 $value$ 均非空，那么我们需要枚举 $pattern$ 中出现的那个字母（如果两个字母均出现，可以枚举任意一个）对应的长度，使用上面提到的算法进行判断。

对于上面的第三条，我们可以根据「对称性」减少代码的编写的复杂度：我们还是固定枚举 $\ell_a$，但如果 $c_a<\ell_p-c_a$，即 $a$ 出现的次数少于 $b$ 出现的次数，那么我们就将 $pattern$ 中所有的 $a$ 替换成 $b$，$b$ 替换成 $a$。这样做就保证了 **a 出现了至少一次（$c_a>0$），枚举 $\ell_a$ 就不会有任何问题**，同时不会影响答案的正确性。

这样一来，我们就可以优化判断的逻辑：

1. 我们首先保证 $pattern$ 中 $a$ 出现的次数不少于 $b$ 出现的次数。如果不满足，我们就将 $a$ 和 $b$ 互相替换；
2. 如果 $value$ 为空，那么要求 $pattern$ 也为空（$\ell_p=0$）或者只出现了字母 $a$（$\ell_p-c_a=0$），这两种情况均等同于 $\ell_p-c_a=0$。在其余情况下，都无法匹配成功；
3. 如果 $pattern$ 为空且 $value$ 不为空，那么无法匹配成功；
4. 如果 $pattern$ 和 $value$ 均非空，我们就可以枚举 $\ell_a$ 并使用上面提到的算法进行判断。

下面给出的代码遵循了这样的逻辑。读者也可以尝试自己归纳出一套逻辑并编写代码。

```C++
class Solution {
public:
    bool patternMatching(string pattern, string value) {
        int count_a = 0, count_b = 0;
        for (char ch: pattern) {
            if (ch == 'a') {
                ++count_a;
            } else {
                ++count_b;
            }
        }
        if (count_a < count_b) {
            swap(count_a, count_b);
            for (char& ch: pattern) {
                ch = (ch == 'a' ? 'b' : 'a');
            }
        }
        if (value.empty()) {
            return count_b == 0;
        }
        if (pattern.empty()) {
            return false;
        }
        for (int len_a = 0; count_a * len_a <= value.size(); ++len_a) {
            int rest = value.size() - count_a * len_a;
            if ((count_b == 0 && rest == 0) || (count_b != 0 && rest % count_b == 0)) {
                int len_b = (count_b == 0 ? 0 : rest / count_b);
                int pos = 0;
                bool correct = true;
                string value_a, value_b;
                for (char ch: pattern) {
                    if (ch == 'a') {
                        string sub = value.substr(pos, len_a);
                        if (!value_a.size()) {
                            value_a = move(sub);
                        } else if (value_a != sub) {
                            correct = false;
                            break;
                        }
                        pos += len_a;
                    } else {
                        string sub = value.substr(pos, len_b);
                        if (!value_b.size()) {
                            value_b = move(sub);
                        } else if (value_b != sub) {
                            correct = false;
                            break;
                        }
                        pos += len_b;
                    }
                }
                if (correct && value_a != value_b) {
                    return true;
                }
            }
        }
        return false;
    }
};
```

```C++
// C++17
class Solution {
public:
    bool patternMatching(string pattern, string value) {
        int count_a = 0, count_b = 0;
        for (char ch: pattern) {
            if (ch == 'a') {
                ++count_a;
            } else {
                ++count_b;
            }
        }
        if (count_a < count_b) {
            swap(count_a, count_b);
            for (char& ch: pattern) {
                ch = (ch == 'a' ? 'b' : 'a');
            }
        }
        if (value.empty()) {
            return count_b == 0;
        }
        if (pattern.empty()) {
            return false;
        }
        string_view v_value(value);
        for (int len_a = 0; count_a * len_a <= value.size(); ++len_a) {
            int rest = value.size() - count_a * len_a;
            if ((count_b == 0 && rest == 0) || (count_b != 0 && rest % count_b == 0)) {
                int len_b = (count_b == 0 ? 0 : rest / count_b);
                int pos = 0;
                bool correct = true;
                string_view value_a, value_b;
                for (char ch: pattern) {
                    if (ch == 'a') {
                        string_view sub = v_value.substr(pos, len_a);
                        if (!value_a.size()) {
                            value_a = sub;
                        } else if (value_a != sub) {
                            correct = false;
                            break;
                        }
                        pos += len_a;
                    } else {
                        string_view sub = v_value.substr(pos, len_b);
                        if (!value_b.size()) {
                            value_b = sub;
                        } else if (value_b != sub) {
                            correct = false;
                            break;
                        }
                        pos += len_b;
                    }
                }
                if (correct && value_a != value_b) {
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
    public boolean patternMatching(String pattern, String value) {
        int count_a = 0, count_b = 0;
        for (char ch: pattern.toCharArray()) {
            if (ch == 'a') {
                ++count_a;
            } else {
                ++count_b;
            }
        }
        if (count_a < count_b) {
            int temp = count_a;
            count_a = count_b;
            count_b = temp;
            char[] array = pattern.toCharArray();
            for (int i = 0; i < array.length; i++) {
                array[i] = array[i] == 'a' ? 'b' : 'a';
            }
            pattern = new String(array);
        }
        if (value.length() == 0) {
            return count_b == 0;
        }
        if (pattern.length() == 0) {
            return false;
        }
        for (int len_a = 0; count_a * len_a <= value.length(); ++len_a) {
            int rest = value.length() - count_a * len_a;
            if ((count_b == 0 && rest == 0) || (count_b != 0 && rest % count_b == 0)) {
                int len_b = (count_b == 0 ? 0 : rest / count_b);
                int pos = 0;
                boolean correct = true;
                String value_a = "", value_b = "";
                for (char ch: pattern.toCharArray()) {
                    if (ch == 'a') {
                        String sub = value.substring(pos, pos + len_a);
                        if (value_a.length() == 0) {
                            value_a = sub;
                        } else if (!value_a.equals(sub)) {
                            correct = false;
                            break;
                        }
                        pos += len_a;
                    } else {
                        String sub = value.substring(pos, pos + len_b);
                        if (value_b.length() == 0) {
                            value_b = sub;
                        } else if (!value_b.equals(sub)) {
                            correct = false;
                            break;
                        }
                        pos += len_b;
                    }
                }
                if (correct && !value_a.equals(value_b)) {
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
    def patternMatching(self, pattern: str, value: str) -> bool:
        count_a = sum(1 for ch in pattern if ch == 'a')
        count_b = len(pattern) - count_a
        if count_a < count_b:
            count_a, count_b = count_b, count_a
            pattern = ''.join('a' if ch == 'b' else 'b' for ch in pattern)

        if not value:
            return count_b == 0
        if not pattern:
            return False

        for len_a in range(len(value) // count_a + 1):
            rest = len(value) - count_a * len_a
            if (count_b == 0 and rest == 0) or (count_b != 0 and rest % count_b == 0):
                len_b = 0 if count_b == 0 else rest // count_b
                pos, correct = 0, True
                value_a, value_b = None, None
                for ch in pattern:
                    if ch == 'a':
                        sub = value[pos:pos+len_a]
                        if not value_a:
                            value_a = sub
                        elif value_a != sub:
                            correct = False
                            break
                        pos += len_a
                    else:
                        sub = value[pos:pos+len_b]
                        if not value_b:
                            value_b = sub
                        elif value_b != sub:
                            correct = False
                            break
                        pos += len_b
                if correct and value_a != value_b:
                    return True

        return False
```

```Go
func patternMatching(pattern string, value string) bool {
    countA, countB := 0, 0
    for i := 0; i < len(pattern); i++ {
        if pattern[i] == 'a' {
            countA++
        } else {
            countB++
        }
    }
    if countA < countB {
        countA, countB = countB, countA
        tmp := ""
        for i := 0; i < len(pattern); i++ {
            if pattern[i] == 'a' {
                tmp += "b"
            } else {
                tmp += "a"
            }
        }
        pattern = tmp
    }
    if len(value) == 0 {
        return countB == 0
    }
    if len(pattern) == 0 {
        return false
    }

    for lenA := 0; countA * lenA <= len(value); lenA++ {
        rest := len(value) - countA * lenA
        if (countB == 0 && rest == 0) || (countB != 0 && rest % countB == 0) {
            var lenB int
            if countB == 0 {
                lenB = 0
            } else {
                lenB = rest / countB
            }
            pos, correct := 0, true
            var valueA, valueB string
            for i := 0; i < len(pattern); i++ {
                if pattern[i] == 'a' {
                    sub := value[pos:pos+lenA]
                    if len(valueA) == 0 {
                        valueA = sub
                    } else if valueA != sub {
                        correct = false
                        break
                    }
                    pos += lenA
                } else {
                    sub := value[pos:pos+lenB]
                    if len(valueB) == 0 {
                        valueB = sub
                    } else if valueB != sub {
                        correct = false
                        break
                    }
                    pos += lenB
                }
            }
            if correct && valueA != valueB {
                return true
            }
        }
    }
    return false
}
```

```C
bool patternMatching(char* pattern, char* value) {
    int count_a = 0, count_b = 0;
    int len_pat = strlen(pattern);
    int len_val = strlen(value);
    for (int i = 0; i < len_pat; i++) {
        if (pattern[i] == 'a') {
            ++count_a;
        } else {
            ++count_b;
        }
    }
    if (count_a < count_b) {
        int t = count_a;
        count_a = count_b, count_b = t;
        for (int i = 0; i < len_pat; i++) {
            if (pattern[i] == 'a') {
                pattern[i] = 'b';
            } else {
                pattern[i] = 'a';
            }
        }
    }
    if (len_val == 0) {
        return count_b == 0;
    }
    if (len_pat == 0) {
        return false;
    }
    for (int len_a = 0; count_a * len_a <= len_val; ++len_a) {
        int rest = len_val - count_a * len_a;
        if ((count_b == 0 && rest == 0) ||
            (count_b != 0 && rest % count_b == 0)) {
            int len_b = (count_b == 0 ? 0 : rest / count_b);
            int pos = 0;
            char value_a[1001], value_b[1001], sub[1001];
            value_a[0] = value_b[0] = sub[0] = '\0';
            bool correct = true;
            for (int i = 0; i < len_pat; i++) {
                if (pattern[i] == 'a') {
                    for (int j = 0; j < len_a; j++) sub[j] = value[j + pos];
                    sub[len_a] = '\0';
                    if (!strlen(value_a)) {
                        strcpy(value_a, sub);
                    } else if (strcmp(value_a, sub)) {
                        correct = false;
                        break;
                    }
                    pos += len_a;
                } else {
                    for (int j = 0; j < len_b; j++) sub[j] = value[j + pos];
                    sub[len_b] = '\0';
                    if (!strlen(value_b)) {
                        strcpy(value_b, sub);
                    } else if (strcmp(value_b, sub)) {
                        correct = false;
                        break;
                    }
                    pos += len_b;
                }
            }
            if (correct && strcmp(value_a, value_b)) {
                return true;
            }
        }
    }
    return false;
}
```

**复杂度分析**

本题的时空复杂度不易分析（因为涉及到二元一次方程解的个数），这里只近似地给出一个结果。

- 时间复杂度：$O(\ell_v^2)$，其中 $\ell_p$ 和 $\ell_v$ 分别是 $pattern$ 和 $value$ 的长度。由于 $\ell_a$ 必须是 $[0,\dfrac{\ell_v}{c_a}]$ 中的自然数，并且 $\dfrac{1}{2}\ell_p\le c_a\le \ell_p$，因此方程解的个数为 $O(\dfrac{\ell_v}{\ell_p})$。对于每一组解，我们需要 $O(\ell_p+\ell_v)$ 的时间来进行判断，因此总时间复杂度为 $O((\ell_p+\ell_v)\dfrac{\ell_v}{\ell_p})$。根据大 $O$ 表示法的定义（渐进上界），可以看成 $O(\ell_v^2)$。
- 空间复杂度：$O(\ell_v)$。我们需要存储 $a$ 和 $b$ 对应的子串，它们的长度之和不会超过 $\ell_v$。
