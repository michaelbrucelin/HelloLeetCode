### [丑数 III](https://leetcode.cn/problems/ugly-number-iii/solutions/4057965/chou-shu-iii-by-leetcode-solution-t022/)

#### 方法一：二分查找 + 容斥原理

**思路与算法**

由于 $n$ 最大可以取到 $10^9$，我们无法从小到大依次枚举丑数，必须换一个角度思考：与其按顺序找出每一个丑数，不如统计不超过某个数的丑数有多少个。

记 $f(x)$ 为区间 $[1,x]$ 内丑数的个数，也就是 $[1,x]$ 中能被 $a$、$b$、$c$ 中至少一个整除的正整数个数。记 $A$、$B$、$C$ 分别为 $[1,x]$ 中能被 $a$、$b$、$c$ 整除的数构成的集合，根据容斥原理有：

$$\vert A\cup B\cup C\vert =\vert A\vert +\vert B\vert +\vert C\vert -\vert A\cap B\vert -\vert A\cap C\vert -\vert B\cap C\vert +\vert A\cap B\cap C\vert$$

其中：

- $[1,x]$ 中能被 $a$ 整除的数有 $\Big\lfloor\dfrac{x}{a}\Big\rfloor$ 个，即 $\vert A\vert =\Big\lfloor\dfrac{x}{a}\Big\rfloor$，同理 $\vert B\vert =\Big\lfloor\dfrac{x}{b}\Big\rfloor$，\vert $C\vert =\Big\lfloor\dfrac{x}{c}\Big\rfloor$；
- 一个数同时能被 $a$ 和 $b$ 整除，当且仅当它能被 $lcm(a,b)$ 整除，因此 $\vert A\cap B\vert =\Big\lfloor\dfrac{x}{lcm(a,b)}\Big\rfloor$，同理可得 $\vert A\cap C\vert$ 与 $\vert B\cap C\vert$；
- 一个数同时能被 $a$、$b$、$c$ 整除，当且仅当它能被 $lcm(a,b,c)$ 整除，因此 $\vert A\cap B\cap C\vert =\Big\lfloor\dfrac{x}{lcm(a,b,c)}\Big\rfloor$。

于是我们就得到了 $f(x)$ 的计算式：

$$f(x)=\Big\lfloor\dfrac{x}{a}\Big\rfloor +\Big\lfloor\dfrac{x}{b}\Big\rfloor +\Big\lfloor\dfrac{x}{c}\Big\rfloor -\Big\lfloor\dfrac{x}{lcm(a,b)}\Big\rfloor -\Big\lfloor\dfrac{x}{lcm(a,c)}\Big\rfloor -\Big\lfloor\dfrac{x}{lcm(b,c)}\Big\rfloor +\Big\lfloor\dfrac{x}{lcm(a,b,c)}\Big\rfloor$$

显然 $f(x)$ 单调不减：$x$ 变大时，$[1,x]$ 只会包含更多的数，其中的丑数个数不会减少。

设 $x_0$ 是最小的满足 $f(x_0)\ge n$ 的整数，则 $x_0$ 就是第 $n$ 个丑数：

- 若 $x_0$ 不是丑数，则 $[1,x_0]$ 与 $[1,x_0-1]$ 中的丑数完全相同，即 $f(x_0)=f(x_0-1)$。由 $f(x_0)\ge n$ 可得 $f(x_0-1)\ge n$，与 $x_0$ 的最小性矛盾。因此 $x_0$ 一定是丑数，并且 $f(x_0)=f(x_0-1)+1$；
- 由最小性又有 $f(x_0-1)<n\le f(x_0)$。结合 $f(x_0)=f(x_0-1)+1$ 得到 $f(x_0-1)=n-1$、$f(x_0)=n$。所以不超过 $x_0$ 的丑数恰好有 $n$ 个，$x_0$ 就是第 $n$ 个丑数。

因此我们可以对答案进行二分查找：在 $[1,2\times 10^9]$ 中二分枚举 $x$（题目保证答案在该范围内），若 $f(x)\ge n$ 说明答案不超过 $x$，否则答案大于 $x$。二分结束时左端点即为答案。

**代码**

```C++
class Solution {
public:
    int nthUglyNumber(int n, int a, int b, int c) {
        // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
        long long lab = lcm((long long)a, (long long)b);
        long long lac = lcm((long long)a, (long long)c);
        long long lbc = lcm((long long)b, (long long)c);
        long long labc = lcm(lab, (long long)c);

        // 容斥原理：计算 [1, x] 中丑数的个数
        auto countUgly = [&](long long x) -> long long {
            return x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc;
        };

        // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
        long long lo = 1, hi = 2000000000LL;
        while (lo < hi) {
            long long mid = lo + (hi - lo) / 2;
            if (countUgly(mid) >= n) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int)lo;
    }
};
```

```Go
func nthUglyNumber(n int, a int, b int, c int) int {
    // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
    aa, bb, cc := int64(a), int64(b), int64(c)
    lab := lcm(aa, bb)
    lac := lcm(aa, cc)
    lbc := lcm(bb, cc)
    labc := lcm(lab, cc)

    // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
    lo, hi := int64(1), int64(2000000000)
    for lo < hi {
        mid := lo + (hi-lo)/2
        if countUgly(mid, aa, bb, cc, lab, lac, lbc, labc) >= int64(n) {
            hi = mid
        } else {
            lo = mid + 1
        }
    }
    return int(lo)
}

// 容斥原理：计算 [1, x] 中丑数的个数
func countUgly(x, a, b, c, lab, lac, lbc, labc int64) int64 {
    return x/a + x/b + x/c - x/lab - x/lac - x/lbc + x/labc
}

func lcm(x, y int64) int64 {
    return x / gcd(x, y) * y
}

func gcd(x, y int64) int64 {
    for y != 0 {
        x, y = y, x%y
    }
    return x
}
```

```Python
class Solution:
    def nthUglyNumber(self, n: int, a: int, b: int, c: int) -> int:
        # 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
        lab = math.lcm(a, b)
        lac = math.lcm(a, c)
        lbc = math.lcm(b, c)
        labc = math.lcm(lab, c)

        # 容斥原理：计算 [1, x] 中丑数的个数
        def countUgly(x: int) -> int:
            return x // a + x // b + x // c - x // lab - x // lac - x // lbc + x // labc

        # 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
        lo, hi = 1, 2 * 10 ** 9
        while lo < hi:
            mid = (lo + hi) // 2
            if countUgly(mid) >= n:
                hi = mid
            else:
                lo = mid + 1
        return lo
```

```Java
class Solution {
    public int nthUglyNumber(int n, int a, int b, int c) {
        // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
        long lab = lcm(a, b);
        long lac = lcm(a, c);
        long lbc = lcm(b, c);
        long labc = lcm(lab, c);

        // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
        long lo = 1, hi = 2000000000L;
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            if (countUgly(mid, a, b, c, lab, lac, lbc, labc) >= n) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int) lo;
    }

    // 容斥原理：计算 [1, x] 中丑数的个数
    private long countUgly(long x, long a, long b, long c, long lab, long lac, long lbc, long labc) {
        return x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc;
    }

    private long lcm(long x, long y) {
        return x / gcd(x, y) * y;
    }

    private long gcd(long x, long y) {
        while (y != 0) {
            long temp = y;
            y = x % y;
            x = temp;
        }
        return x;
    }
}
```

```TypeScript
function nthUglyNumber(n: number, a: number, b: number, c: number): number {
    // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
    const lab = lcm(a, b);
    const lac = lcm(a, c);
    const lbc = lcm(b, c);
    const labc = lcm(lab, c);

    // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
    let lo = 1;
    let hi = 2000000000;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        if (countUgly(mid, a, b, c, lab, lac, lbc, labc) >= n) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}

// 容斥原理：计算 [1, x] 中丑数的个数
function countUgly(x: number, a: number, b: number, c: number, lab: number, lac: number, lbc: number, labc: number): number {
    return Math.floor(x / a) + Math.floor(x / b) + Math.floor(x / c)
        - Math.floor(x / lab) - Math.floor(x / lac) - Math.floor(x / lbc) + Math.floor(x / labc);
}

// 答案不超过 2 * 10^9，超过该上界的最小公倍数在计数时恒不产生贡献，
// 将其截断为 2 * 10^9 + 1 可以避免超出 Number 的精确表示范围
function lcm(x: number, y: number): number {
    return Math.min(x / gcd(x, y) * y, 2000000001);
}

function gcd(x: number, y: number): number {
    while (y !== 0) {
        [x, y] = [y, x % y];
    }
    return x;
}
```

```JavaScript
var nthUglyNumber = function(n, a, b, c) {
    // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
    const lab = lcm(a, b);
    const lac = lcm(a, c);
    const lbc = lcm(b, c);
    const labc = lcm(lab, c);

    // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
    let lo = 1;
    let hi = 2000000000;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        if (countUgly(mid, a, b, c, lab, lac, lbc, labc) >= n) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
};

// 容斥原理：计算 [1, x] 中丑数的个数
function countUgly(x, a, b, c, lab, lac, lbc, labc) {
    return Math.floor(x / a) + Math.floor(x / b) + Math.floor(x / c)
        - Math.floor(x / lab) - Math.floor(x / lac) - Math.floor(x / lbc) + Math.floor(x / labc);
}

// 答案不超过 2 * 10^9，超过该上界的最小公倍数在计数时恒不产生贡献，
// 将其截断为 2 * 10^9 + 1 可以避免超出 Number 的精确表示范围
function lcm(x, y) {
    return Math.min(x / gcd(x, y) * y, 2000000001);
}

function gcd(x, y) {
    while (y !== 0) {
        [x, y] = [y, x % y];
    }
    return x;
}
```

```CSharp
public class Solution {
    public int NthUglyNumber(int n, int a, int b, int c) {
        // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
        long lab = Lcm(a, b);
        long lac = Lcm(a, c);
        long lbc = Lcm(b, c);
        long labc = Lcm(lab, c);

        // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
        long lo = 1, hi = 2000000000L;
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            if (CountUgly(mid, a, b, c, lab, lac, lbc, labc) >= n) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int) lo;
    }

    // 容斥原理：计算 [1, x] 中丑数的个数
    private long CountUgly(long x, long a, long b, long c, long lab, long lac, long lbc, long labc) {
        return x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc;
    }

    private long Lcm(long x, long y) {
        return x / Gcd(x, y) * y;
    }

    private long Gcd(long x, long y) {
        while (y != 0) {
            long temp = y;
            y = x % y;
            x = temp;
        }
        return x;
    }
}
```

```C
long long gcd(long long x, long long y) {
    while (y != 0) {
        long long temp = y;
        y = x % y;
        x = temp;
    }
    return x;
}

long long lcm(long long x, long long y) {
    return x / gcd(x, y) * y;
}

// 容斥原理：计算 [1, x] 中丑数的个数
long long countUgly(long long x, long long a, long long b, long long c,
                    long long lab, long long lac, long long lbc, long long labc) {
    return x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc;
}

int nthUglyNumber(int n, int a, int b, int c) {
    // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
    long long lab = lcm(a, b);
    long long lac = lcm(a, c);
    long long lbc = lcm(b, c);
    long long labc = lcm(lab, c);

    // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
    long long lo = 1, hi = 2000000000LL;
    while (lo < hi) {
        long long mid = lo + (hi - lo) / 2;
        if (countUgly(mid, a, b, c, lab, lac, lbc, labc) >= n) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return (int)lo;
}
```

```Rust
impl Solution {
    pub fn nth_ugly_number(n: i32, a: i32, b: i32, c: i32) -> i32 {
        let (a, b, c) = (a as i64, b as i64, c as i64);
        // 预处理四个最小公倍数，使得每次计算 f(x) 只需要 O(1) 时间
        let lab = Self::lcm(a, b);
        let lac = Self::lcm(a, c);
        let lbc = Self::lcm(b, c);
        let labc = Self::lcm(lab, c);

        // 二分最小的满足 f(x) >= n 的 x，即为第 n 个丑数
        let mut lo = 1i64;
        let mut hi = 2000000000i64;
        while lo < hi {
            let mid = lo + (hi - lo) / 2;
            if Self::count_ugly(mid, a, b, c, lab, lac, lbc, labc) >= n as i64 {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        lo as i32
    }

    // 容斥原理：计算 [1, x] 中丑数的个数
    fn count_ugly(x: i64, a: i64, b: i64, c: i64, lab: i64, lac: i64, lbc: i64, labc: i64) -> i64 {
        x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc
    }

    fn lcm(x: i64, y: i64) -> i64 {
        x / Self::gcd(x, y) * y
    }

    fn gcd(mut x: i64, mut y: i64) -> i64 {
        while y != 0 {
            let temp = y;
            y = x % y;
            x = temp;
        }
        x
    }
}
```

**复杂度分析**

- 时间复杂度：$O(\log V+\log C)$，其中 $V=2\times 10^9$ 是二分查找的上界，$C=max(a,b,c)$。预处理四个最小公倍数需要 $O(\log C)$ 的时间（欧几里得算法），二分查找的迭代次数为 $O(\log V)$，每次迭代计算 $f(x)$ 只需要常数次整数四则运算。
- 空间复杂度：$O(1)$，我们只需要常数个变量来存储最小公倍数、二分边界以及答案。
