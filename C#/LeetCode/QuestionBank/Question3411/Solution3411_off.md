### [最长乘积等价子数组](https://leetcode.cn/problems/maximum-subarray-with-equal-products/solutions/4059754/zui-chang-cheng-ji-deng-jie-zi-shu-zu-by-or6p/)

#### 方法一：枚举

**思路与算法**

我们直接枚举子数组的起点和终点下标 $(i,j)$，我们在枚举遍历过程中计算每个子数组的元素乘积 $prodVal$，以及每个子数组的最大公因数 $gcdVal$ 与最小公倍数 $lcmVal$，当满足**乘积等价数组**时记录当前子数组长度。当子数组的元素乘积 $prodVal$ 超过 $gcdVal\times lcmVal$ 时则结束。

枚举结束之后，即可得到数组 $nums$ 的**最长乘积等价**子数组的长度。

**代码**

```C++
class Solution {
public:
    int maxLength(vector<int>& nums) {
        int res = 0;
        for (int i = 0; i < nums.size(); i++) {
            long long prodVal = nums[i];
            long long gcdVal = nums[i];
            long long lcmVal = nums[i];
            for (int j = i + 1; j < nums.size(); j++) {
                prodVal = prodVal * nums[j];
                gcdVal = gcd(gcdVal, nums[j]);
                lcmVal = lcm(lcmVal, nums[j]);
                if (prodVal > gcdVal * lcmVal) {
                    break;
                }
                if (prodVal == gcdVal * lcmVal) {
                    res = max(res, j - i + 1);
                }
            }
        }

        return res;
    }
};
```

```Java
class Solution {
    public int maxLength(int[] nums) {
        int res = 0;
        for (int i = 0; i < nums.length; i++) {
            long prodVal = nums[i];
            long gcdVal = nums[i];
            long lcmVal = nums[i];
            for (int j = i + 1; j < nums.length; j++) {
                prodVal = prodVal * nums[j];
                gcdVal = gcd(gcdVal, nums[j]);
                lcmVal = lcmVal * nums[j] / gcd(lcmVal, nums[j]);
                if (prodVal > gcdVal * lcmVal) {
                    break;
                }
                if (prodVal == gcdVal * lcmVal) {
                    res = Math.max(res, j - i + 1);
                }
            }
        }
        return res;
    }

    private long gcd(long a, long b) {
        while (b != 0) {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}
```

```CSharp
public class Solution {
    public int MaxLength(int[] nums) {
        int res = 0;
        for (int i = 0; i < nums.Length; i++) {
            long prodVal = nums[i];
            long gcdVal = nums[i];
            long lcmVal = nums[i];
            for (int j = i + 1; j < nums.Length; j++) {
                prodVal = prodVal * nums[j];
                gcdVal = Gcd(gcdVal, nums[j]);
                lcmVal = lcmVal * nums[j] / Gcd(lcmVal, nums[j]);
                if (prodVal > gcdVal * lcmVal) {
                    break;
                }
                if (prodVal == gcdVal * lcmVal) {
                    res = Math.Max(res, j - i + 1);
                }
            }
        }
        return res;
    }

    private long Gcd(long a, long b) {
        while (b != 0) {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}
```

```Go
func maxLength(nums []int) int {
    res := 0
    gcd := func(a, b int64) int64 {
        for b != 0 {
            a, b = b, a % b
        }
        return a
    }

    for i := 0; i < len(nums); i++ {
        prodVal := int64(nums[i])
        gcdVal := int64(nums[i])
        lcmVal := int64(nums[i])
        for j := i + 1; j < len(nums); j++ {
            prodVal = prodVal * int64(nums[j])
            gcdVal = gcd(gcdVal, int64(nums[j]))
            lcmVal = lcmVal * int64(nums[j]) / gcd(lcmVal, int64(nums[j]))
            if prodVal > gcdVal * lcmVal {
                break
            }
            if prodVal == gcdVal * lcmVal {
                length := j - i + 1
                if length > res {
                    res = length
                }
            }
        }
    }
    return res
}
```

```Python
class Solution:
    def maxLength(self, nums: List[int]) -> int:
        res = 0
        for i in range(len(nums)):
            prod_val = nums[i]
            gcd_val = nums[i]
            lcm_val = nums[i]
            for j in range(i + 1, len(nums)):
                prod_val = prod_val * nums[j]
                gcd_val = gcd(gcd_val, nums[j])
                lcm_val = lcm(lcm_val, nums[j])
                if prod_val > gcd_val * lcm_val:
                    break
                if prod_val == gcd_val * lcm_val:
                    res = max(res, j - i + 1)
        return res
```

```C
long long gcd_ll(long long a, long long b) {
    while (b != 0) {
        long long temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

int maxLength(int* nums, int numsSize) {
    int res = 0;
    for (int i = 0; i < numsSize; i++) {
        long long prodVal = nums[i];
        long long gcdVal = nums[i];
        long long lcmVal = nums[i];
        for (int j = i + 1; j < numsSize; j++) {
            prodVal = prodVal * nums[j];
            gcdVal = gcd_ll(gcdVal, nums[j]);
            lcmVal = lcmVal * nums[j] / gcd_ll(lcmVal, nums[j]);
            if (prodVal > gcdVal * lcmVal) {
                break;
            }
            if (prodVal == gcdVal * lcmVal) {
                int length = j - i + 1;
                res = (res > length) ? res : length;
            }
        }
    }
    return res;
}
```

```JavaScript
var maxLength = function(nums) {
    let res = 0;
    const gcd = (a, b) => {
        while (b !== 0) {
            [a, b] = [b, a % b];
        }
        return a;
    };

    for (let i = 0; i < nums.length; i++) {
        let prodVal = nums[i];
        let gcdVal = nums[i];
        let lcmVal = nums[i];
        for (let j = i + 1; j < nums.length; j++) {
            prodVal = prodVal * nums[j];
            gcdVal = gcd(gcdVal, nums[j]);
            lcmVal = lcmVal * nums[j] / gcd(lcmVal, nums[j]);
            if (prodVal > gcdVal * lcmVal) {
                break;
            }
            if (prodVal === gcdVal * lcmVal) {
                res = Math.max(res, j - i + 1);
            }
        }
    }
    return res;
};
```

```TypeScript
function maxLength(nums: number[]): number {
    let res = 0;
    const gcd = (a: number, b: number): number => {
        while (b !== 0) {
            [a, b] = [b, a % b];
        }
        return a;
    };

    for (let i = 0; i < nums.length; i++) {
        let prodVal = nums[i];
        let gcdVal = nums[i];
        let lcmVal = nums[i];
        for (let j = i + 1; j < nums.length; j++) {
            prodVal = prodVal * nums[j];
            gcdVal = gcd(gcdVal, nums[j]);
            lcmVal = lcmVal * nums[j] / gcd(lcmVal, nums[j]);
            if (prodVal > gcdVal * lcmVal) {
                break;
            }
            if (prodVal === gcdVal * lcmVal) {
                res = Math.max(res, j - i + 1);
            }
        }
    }
    return res;
};
```

```Rust
use std::cmp::max;

impl Solution {
    pub fn max_length(nums: Vec<i32>) -> i32 {
        let mut res = 0;

        fn gcd(mut a: i64, mut b: i64) -> i64 {
            while b != 0 {
                let temp = b;
                b = a % b;
                a = temp;
            }
            a
        }

        for i in 0..nums.len() {
            let mut prod_val = nums[i] as i64;
            let mut gcd_val = nums[i] as i64;
            let mut lcm_val = nums[i] as i64;
            for j in i + 1..nums.len() {
                prod_val = prod_val * nums[j] as i64;
                gcd_val = gcd(gcd_val, nums[j] as i64);
                lcm_val = lcm_val * nums[j] as i64 / gcd(lcm_val, nums[j] as i64);
                if prod_val > gcd_val * lcm_val {
                    break;
                }
                if prod_val == gcd_val * lcm_val {
                    res = max(res, (j - i + 1) as i32);
                }
            }
        }

        res
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n^2\log M)$，其中 $n$ 表示给定数组 $nums$ 的长度，$M$ 表示数组 $nums$ 中的最大元素。子数组的个数是 $O(n^2)$，对于每个子数组计算最大公因数和最小公倍数的时间是 $O(\log M)$，因此时间复杂度是 $O(n^2\log M)$。
- 空间复杂度：$O(1)$。

#### 方法二：滑动窗口

**思路与算法**

我们知道对于**两个正整数** $a$ 和 $b$，有一个恒等式：

$$a\times b=gcd(a,b)\times lcm(a,b)$$

这意味着任意长度为 $2$ 的**子数组**天然满足**乘积等价**条件，因此答案至少为 $2$。而对于**长度大于 2** 的子数组，情况不同。我们将每个数分解为质因数后分析：

- 对于某个质因数 $p$，假设它在子数组 $arr$ 每个元素中的指数分别为 $x_1,x_2,\dots ,x_k$
- 在乘积中 $prod(arr)$，此时 $p$ 的总指数为 $\sum x_i$
- 在最大公因数 $gcd(arr)$ 中，此时 $p$ 的指数为 $min(x_i)$
- 在最小公倍数 $lcm(arr)$ 中，此时 $p$ 的指数为 $max(x_i)$

若要 $prod(arr)=gcd(arr)\times lcm(arr)$ 成立，则必须有 $\sum x_i=min(x_i)+max(x_i)$。这意味着除了一个元素外，其他元素的 $p$ 指数必须为 $0$，即**同一个质因数最多只能出现在一个元素中**。当子数组的**长度** 大于 $2$ 时，具体分析如下：

- 假设指数分别为 $x_1,x_2,\dots ,x_k$，此时我们按照大小顺序排列后为：$x_1^′,x_2^′,\dots ,x_k^′$，此时我们知道：$min(x_i)=x_1^′,max(x_i)=x_k^′$，若使得 $\sum x_i=min(x_i)+max(x_i)=x_1^′+x_k^′$ 成立，则一定满足 $x_2^′=0,\dots ,x_{k-1}^′=0$，而我们知道 $x_1^′\le x_2^′$，因此 $x_1^′=0$，即除了 $x_k^′$ 外，其余元素均为 $0$；

因此，对于长度 $\ge 3$ 的子数组，**乘积等价**的**充要条件**是：子数组中任意两个元素互质（即没有共同的质因数）。

此时，我们可以利用上述性质，可以借助**滑动窗口**在线性时间内求解：

1. **维护窗口内元素两两互质**：用变量 $prodVal$ 表示窗口内所有元素的乘积。当新元素 $x$ 要加入窗口时，检查二者的最大公因数 $gcd(prodVal,x)$：
    - 若 $gcd(prodVal,x)=1$，说明 $x$ 与窗口内所有元素互质，可以直接加入；
    - 若 $gcd(prodVal,x)>1$，说明 $x$ 与窗口内某些元素有公因子，需要从窗口左侧逐个移除元素，直到 $gcd(prodVal,x)=1$；
2. **更新答案**：每次成功加入新元素后，当前窗口长度 $end-start+1$ 即为一个有效的乘积等价子数组长度，更新子数组长度最大值。

我们在计算时，将返回答案初始化为 $2$，因为任意长度为 $2$ 的子数组都满足条件。

**细节**

> 为什么窗口内元素互质等价于乘积等价？

当窗口内元素两两互质时，所有质因数在数组中只出现一次，因此：

- 所有元素的乘积等于各元素本身的乘积
- $gcd(arr)$ 必然为 $1$（因为没有公共质因数）
- $lcm(arr)$ 等于所有元素的乘积（因为质因数互不重叠）

于是 $lcm(arr)\times gcd(arr)=prod(arr)$，条件自然成立。

**代码**

```C++
class Solution {
public:
    int maxLength(vector<int>& nums) {
        int res = 2;
        int prodVal = 1;
        int n = nums.size();
        int start = 0, end = 0;

        while (end < n) {
            while (gcd(prodVal, nums[end]) > 1) {
                prodVal /= nums[start];
                start++;
            }
            prodVal *= nums[end];
            res = max(res, end - start + 1);
            end++;
        }
        return res;
    }
};
```

```Java
class Solution {
    public int maxLength(int[] nums) {
        int res = 2;
        int prodVal = 1;
        int n = nums.length;
        int start = 0, end = 0;

        while (end < n) {
            while (gcd(prodVal, nums[end]) > 1) {
                prodVal /= nums[start];
                start++;
            }
            prodVal *= nums[end];
            res = Math.max(res, end - start + 1);
            end++;
        }
        return res;
    }

    private int gcd(int num1, int num2) {
        while (num2 != 0) {
            int temp = num1;
            num1 = num2;
            num2 = temp % num2;
        }
        return num1;
    }
}
```

```CSharp
public class Solution {
    public int MaxLength(int[] nums) {
        int res = 2;
        int prodVal = 1;
        int n = nums.Length;
        int start = 0, end = 0;

        while (end < n) {
            while (Gcd(prodVal, nums[end]) > 1) {
                prodVal /= nums[start];
                start++;
            }
            prodVal *= nums[end];
            res = Math.Max(res, end - start + 1);
            end++;
        }
        return res;
    }

    private int Gcd(int num1, int num2) {
        while (num2 != 0) {
            int temp = num1;
            num1 = num2;
            num2 = temp % num2;
        }
        return num1;
    }
}
```

```Go
func maxLength(nums []int) int {
    res := 2
    prodVal := 1
    n := len(nums)
    start, end := 0, 0

    gcd := func(a, b int) int {
        for b != 0 {
            a, b = b, a % b
        }
        return a
    }

    for end < n {
        for gcd(prodVal, nums[end]) > 1 {
            prodVal /= nums[start]
            start++
        }
        prodVal *= nums[end]
        if end - start + 1 > res {
            res = end - start + 1
        }
        end++
    }
    return res
}
```

```Python
class Solution:
    def maxLength(self, nums: List[int]) -> int:
        from math import gcd

        res = 2
        prod_val = 1
        n = len(nums)
        start, end = 0, 0

        while end < n:
            while gcd(prod_val, nums[end]) > 1:
                prod_val //= nums[start]
                start += 1
            prod_val *= nums[end]
            res = max(res, end - start + 1)
            end += 1

        return res
```

```C
int gcd(int a, int b) {
    while (b != 0) {
        int temp = a;
        a = b;
        b = temp % b;
    }
    return a;
}

int maxLength(int* nums, int numsSize) {
    int res = 2;
    int prodVal = 1;
    int n = numsSize;
    int start = 0, end = 0;

    while (end < n) {
        while (gcd(prodVal, nums[end]) > 1) {
            prodVal /= nums[start];
            start++;
        }
        prodVal *= nums[end];
        int length = end - start + 1;
        res = (res > length) ? res : length;
        end++;
    }
    return res;
}
```

```JavaScript
var maxLength = function(nums) {
    let res = 2;
    let prodVal = 1;
    const n = nums.length;
    let start = 0, end = 0;

    const gcd = (a, b) => {
        while (b !== 0) {
            [a, b] = [b, a % b];
        }
        return a;
    };

    while (end < n) {
        while (gcd(prodVal, nums[end]) > 1) {
            prodVal = Math.floor(prodVal / nums[start]);
            start++;
        }
        prodVal *= nums[end];
        res = Math.max(res, end - start + 1);
        end++;
    }
    return res;
};
```

```TypeScript
function maxLength(nums: number[]): number {
    let res = 2;
    let prodVal = 1;
    const n = nums.length;
    let start = 0;
    let end = 0;

    const gcd = (a: number, b: number): number => {
        while (b !== 0) {
            [a, b] = [b, a % b];
        }
        return a;
    };

    while (end < n) {
        while (gcd(prodVal, nums[end]) > 1) {
            prodVal = Math.floor(prodVal / nums[start]);
            start++;
        }
        prodVal *= nums[end];
        res = Math.max(res, end - start + 1);
        end++;
    }
    return res;
}
```

```Rust
fn max_length(nums: Vec<i32>) -> i32 {
    let mut res = 2;
    let mut prod_val = 1;
    let n = nums.len();
    let mut start = 0;
    let mut end = 0;

    let gcd = |mut a: i32, mut b: i32| -> i32 {
        while b != 0 {
            let temp = a % b;
            a = b;
            b = temp;
        }
        a
    };

    while end < n {
        while gcd(prod_val, nums[end]) > 1 {
            prod_val /= nums[start];
            start += 1;
        }
        prod_val *= nums[end];
        res = res.max((end - start + 1) as i32);
        end += 1;
    }
    res
}
```

**复杂度分析**

- 时间复杂度：$O(n\log M)$，其中 $n$ 表示给定数组 $nums$ 的长度，$M$ 表示数组 $nums$ 中的最大元素。滑动窗口的左右端点最多各遍历数组一次，每次移动端点时计算最大公因数的时间是 $O(\log M)$，因此时间复杂度是 $O(n\log M)$。
- 空间复杂度：$O(1)$。
