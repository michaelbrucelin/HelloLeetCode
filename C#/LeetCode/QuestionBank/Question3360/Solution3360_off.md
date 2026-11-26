### [移除石头游戏](https://leetcode.cn/problems/stone-removal-game/solutions/4057473/yi-chu-shi-tou-you-xi-by-leetcode-soluti-1jlo/)

#### 方法一：模拟

**思路与算法**

每次操作需要移除的石头数都是固定的，依次为 $10,9,8,\dots$，双方没有其他选择，因此直接按照规则模拟即可。

用 $take$ 表示当前操作需要移除的石头数，用 $k$ 记录已经完成的操作次数，初始时 $take=10,k=0$。如果剩余石头数 $n\ge take$，则当前玩家可以完成操作，将 $n$ 减少 $take$，将 $take$ 减少 $1$，并将 $k$ 增加 $1$。重复上述过程，直到剩余石头不足以完成下一次操作。

由于 $Alice$ 先手，奇数次操作由 $Alice$ 完成，偶数次操作由 $Bob$ 完成。游戏结束时，最后一次成功操作的玩家获胜，因此当且仅当 $k$ 为奇数时，$Alice$ 获胜。当 $k=0$ 时，$Alice$ 无法完成第一次操作，同样返回 $false$。

**代码**

```C++
class Solution {
public:
    bool canAliceWin(int n) {
        int take = 10, k = 0;
        while (n >= take) {
            n -= take;
            take--;
            k++;
        }
        return k % 2 == 1;
    }
};
```

```Java
class Solution {
    public boolean canAliceWin(int n) {
        int take = 10, k = 0;
        while (n >= take) {
            n -= take;
            take--;
            k++;
        }
        return k % 2 == 1;
    }
}
```

```Python
class Solution:
    def canAliceWin(self, n: int) -> bool:
        take, k = 10, 0
        while n >= take:
            n -= take
            take -= 1
            k += 1
        return k % 2 == 1
```

```Go
func canAliceWin(n int) bool {
    take, k := 10, 0
    for n >= take {
        n -= take
        take--
        k++
    }
    return k%2 == 1
}
```

```CSharp
public class Solution {
    public bool CanAliceWin(int n) {
        int take = 10, k = 0;
        while (n >= take) {
            n -= take;
            take--;
            k++;
        }
        return k % 2 == 1;
    }
}
```

```C
bool canAliceWin(int n) {
    int take = 10, k = 0;
    while (n >= take) {
        n -= take;
        take--;
        k++;
    }
    return k % 2 == 1;
}
```

```JavaScript
var canAliceWin = function(n) {
    let take = 10, k = 0;
    while (n >= take) {
        n -= take;
        take--;
        k++;
    }
    return k % 2 === 1;
};
```

```TypeScript
function canAliceWin(n: number): boolean {
    let take = 10, k = 0;
    while (n >= take) {
        n -= take;
        take--;
        k++;
    }
    return k % 2 === 1;
}
```

```Rust
impl Solution {
    pub fn can_alice_win(mut n: i32) -> bool {
        let (mut take, mut k) = (10, 0);
        while n >= take {
            n -= take;
            take -= 1;
            k += 1;
        }
        k % 2 == 1
    }
}
```

**复杂度分析**

- 时间复杂度：$O(1)$。由于 $n\le 50$，而前 $8$ 次操作共需要移除 $10+9+\dots +3=52$ 个石头，因此最多执行 $7$ 次循环。
- 空间复杂度：$O(1)$。只使用了若干额外变量。

#### 方法二：数学

**思路与算法**

我们可以直接计算游戏能够完成的操作次数，而不必逐次模拟。

设前 $k$ 次操作共移除 $S_k$ 个石头。第 $i$ 次操作需要移除 $11-i$ 个石头，根据等差数列求和公式，有

$$S_k=10+9+\dots +(11-k)=\dfrac{k(10+(11-k))}{2}=\dfrac{k(21-k)}{2},$$

其中 $S_0=0$。由于 $n\le 50$，而 $S_{10}=55$，所以游戏不可能完成 $10$ 次操作，只需要考虑 $0\le k\le 9$。

在这个范围内，$S_{k+1}-S_k=10-k>0$，即累计移除的石头数严格递增。若游戏恰好完成 $k$ 次操作，则前 $k$ 次操作所需的石头数不超过 $n$，但前 $k+1$ 次操作所需的石头数超过 $n$，即

$$S_k\le n<S_{k+1}.$$

因此，问题转化为在 $0\le k\le 9$ 的范围内求满足 $S_k\le n$ 的最大整数 $k$。将求和公式代入并整理，得到

$$\dfrac{k(21-k)}{2}\le n\Longleftrightarrow k^2-21k+2n\ge 0.$$

对应二次方程的判别式为 $\Delta =21^2-4\cdot 2n=441-8n$，两个根为 $\dfrac{21-\sqrt{441-8n}}{2}$ 和 $\dfrac{21+\sqrt{441-8n}}{2}$。由于二次项系数为正，不等式的解为

$$k\le \dfrac{21-\sqrt{441-8n}}{2}或k\ge \dfrac{21+\sqrt{441-8n}}{2}.$$

在本题 $1\le n\le 50$ 的范围内，较小的根位于 $[0,10)$，而较大的根大于 $10$。结合 $0\le k\le 9$，只能取第一种情况。取不超过较小根的最大整数，就得到能够完成的操作次数

$$k=\Bigg\lfloor \dfrac{21-\sqrt{441-8n}}{2}\Bigg\rfloor .$$

最后，与方法一相同，当且仅当 $k$ 为奇数时，$Alice$ 获胜。

**代码**

```C++
class Solution {
public:
    bool canAliceWin(int n) {
        int k = (21 - sqrt(441 - 8 * n)) / 2;
        return k % 2 == 1;
    }
};
```

```Java
class Solution {
    public boolean canAliceWin(int n) {
        int k = (int) ((21 - Math.sqrt(441 - 8 * n)) / 2);
        return k % 2 == 1;
    }
}
```

```Python
from math import sqrt

class Solution:
    def canAliceWin(self, n: int) -> bool:
        k = int((21 - sqrt(441 - 8 * n)) / 2)
        return k % 2 == 1
```

```Go
func canAliceWin(n int) bool {
    k := int((21 - math.Sqrt(float64(441-8*n))) / 2)
    return k%2 == 1
}
```

```CSharp
public class Solution {
    public bool CanAliceWin(int n) {
        int k = (int)((21 - Math.Sqrt(441 - 8 * n)) / 2);
        return k % 2 == 1;
    }
}
```

```C
bool canAliceWin(int n) {
    int k = (21 - sqrt(441 - 8 * n)) / 2;
    return k % 2 == 1;
}
```

```JavaScript
var canAliceWin = function(n) {
    const k = Math.floor((21 - Math.sqrt(441 - 8 * n)) / 2);
    return k % 2 === 1;
};
```

```TypeScript
function canAliceWin(n: number): boolean {
    const k = Math.floor((21 - Math.sqrt(441 - 8 * n)) / 2);
    return k % 2 === 1;
}
```

```Rust
impl Solution {
    pub fn can_alice_win(n: i32) -> bool {
        let k = ((21.0 - ((441 - 8 * n) as f64).sqrt()) / 2.0) as i32;
        k % 2 == 1
    }
}
```

**复杂度分析**

- 时间复杂度：$O(1)$。只需进行常数次算术运算和一次平方根运算。
- 空间复杂度：$O(1)$。只使用了若干额外变量。
