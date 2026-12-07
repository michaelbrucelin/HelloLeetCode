### [喂仓鼠所需的最少食物桶数](https://leetcode.cn/problems/minimum-number-of-food-buckets-to-feed-the-hamsters/solutions/1127122/cong-fang-wu-shou-ji-yu-shui-xu-yao-de-z-w2vj/)

#### 方法一：贪心

**思路与算法**

我们可以对输入字符串 $hamsters$ 从左到右进行一次遍历。

每当我们遍历到一只仓鼠时，可以有如下选择：

- 如果仓鼠的左侧或右侧已经有食物桶，那么无需再放置食物桶。
- 如果仓鼠的两侧都没有食物桶，那么优先在仓鼠的**右侧**放置食物桶。这是因为我们从左到右遍历，当遍历到位置 $i$ 时，前面所有仓鼠的旁边都已经有食物桶。因此，在左侧放置食物桶不能为前面的仓鼠带来额外收益，而在右侧放置食物桶，还可能同时喂到后面的仓鼠。
    如果右侧无法放置食物桶，例如右侧有另一只仓鼠或者已经到达边界，那么只能在左侧放置。如果左侧也无法放置，就无法喂到所有仓鼠，返回 $-1$。

我们可以通过修改字符串来标记食物桶的位置，从而实现上述算法。也可以不修改字符串：每当在仓鼠的右侧放置食物桶时，直接**跳过后续的两个位置**。如果字符串形如 $H.H$，在第一只仓鼠的右侧，也就是两只仓鼠之间放置食物桶，就能同时喂到这两只仓鼠，因此无需再考虑第二只仓鼠。如果字符串形如 $H..$，后续两个位置都没有仓鼠，也可以全部跳过。

**代码**

```C++
class Solution {
public:
    int minimumBuckets(string hamsters) {
        int n = hamsters.size();
        int ans = 0;
        for (int i = 0; i < n; ++i) {
            if (hamsters[i] == 'H') {
                if (i + 1 < n && hamsters[i + 1] == '.') {
                    ++ans;
                    // 直接跳过后续的两个位置
                    i += 2;
                }
                else if (i - 1 >= 0 && hamsters[i - 1] == '.') {
                    ++ans;
                }
                else {
                    return -1;
                }
            }
        }
        return ans;
    }
};
```

```Python
class Solution:
    def minimumBuckets(self, hamsters: str) -> int:
        n = len(hamsters)
        i = ans = 0
        while i < n:
            if hamsters[i] == "H":
                if i + 1 < n and hamsters[i + 1] == ".":
                    ans += 1
                    # 直接跳过后续的两个位置
                    i += 2
                elif i - 1 >= 0 and hamsters[i - 1] == ".":
                    ans += 1
                else:
                    return -1
            i += 1
        return ans
```

```Java
class Solution {
    public int minimumBuckets(String hamsters) {
        int n = hamsters.length();
        int ans = 0;
        for (int i = 0; i < n; ++i) {
            if (hamsters.charAt(i) == 'H') {
                if (i + 1 < n && hamsters.charAt(i + 1) == '.') {
                    ++ans;
                    // 直接跳过后续的两个位置
                    i += 2;
                }
                else if (i - 1 >= 0 && hamsters.charAt(i - 1) == '.') {
                    ++ans;
                }
                else {
                    return -1;
                }
            }
        }
        return ans;
    }
}
```

```CSharp
public class Solution {
    public int MinimumBuckets(string hamsters) {
        int n = hamsters.Length;
        int ans = 0;
        for (int i = 0; i < n; ++i) {
            if (hamsters[i] == 'H') {
                if (i + 1 < n && hamsters[i + 1] == '.') {
                    ++ans;
                    // 直接跳过后续的两个位置
                    i += 2;
                }
                else if (i - 1 >= 0 && hamsters[i - 1] == '.') {
                    ++ans;
                }
                else {
                    return -1;
                }
            }
        }
        return ans;
    }
}
```

```Go
func minimumBuckets(hamsters string) int {
    n := len(hamsters)
    ans := 0
    for i := 0; i < n; i++ {
        if hamsters[i] == 'H' {
            if i+1 < n && hamsters[i+1] == '.' {
                ans++
                // 直接跳过后续的两个位置
                i += 2
            } else if i-1 >= 0 && hamsters[i-1] == '.' {
                ans++
            } else {
                return -1
            }
        }
    }
    return ans
}
```

```C
int minimumBuckets(char* hamsters) {
    int n = strlen(hamsters);
    int ans = 0;
    for (int i = 0; i < n; ++i) {
        if (hamsters[i] == 'H') {
            if (i + 1 < n && hamsters[i + 1] == '.') {
                ++ans;
                // 直接跳过后续的两个位置
                i += 2;
            }
            else if (i - 1 >= 0 && hamsters[i - 1] == '.') {
                ++ans;
            }
            else {
                return -1;
            }
        }
    }
    return ans;
}
```

```JavaScript
var minimumBuckets = function(hamsters) {
    const n = hamsters.length;
    let ans = 0;
    for (let i = 0; i < n; ++i) {
        if (hamsters[i] === 'H') {
            if (i + 1 < n && hamsters[i + 1] === '.') {
                ++ans;
                // 直接跳过后续的两个位置
                i += 2;
            }
            else if (i - 1 >= 0 && hamsters[i - 1] === '.') {
                ++ans;
            }
            else {
                return -1;
            }
        }
    }
    return ans;
};
```

```TypeScript
function minimumBuckets(hamsters: string): number {
    const n = hamsters.length;
    let ans = 0;
    for (let i = 0; i < n; ++i) {
        if (hamsters[i] === 'H') {
            if (i + 1 < n && hamsters[i + 1] === '.') {
                ++ans;
                // 直接跳过后续的两个位置
                i += 2;
            }
            else if (i - 1 >= 0 && hamsters[i - 1] === '.') {
                ++ans;
            }
            else {
                return -1;
            }
        }
    }
    return ans;
}
```

```Rust
impl Solution {
    pub fn minimum_buckets(hamsters: String) -> i32 {
        let n = hamsters.len();
        let hamsters: Vec<char> = hamsters.chars().collect();
        let mut ans = 0;
        let mut i = 0;
        while i < n {
            if hamsters[i] == 'H' {
                if i + 1 < n && hamsters[i + 1] == '.' {
                    ans += 1;
                    // 直接跳过后续的两个位置
                    i += 2;
                }
                else if i >= 1 && hamsters[i - 1] == '.' {
                    ans += 1;
                }
                else {
                    return -1;
                }
            }
            i += 1;
        }
        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是字符串 $hamsters$ 的长度。
- 空间复杂度：$O(1)$。
