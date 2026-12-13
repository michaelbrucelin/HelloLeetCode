### [一次替换后的三元素最大乘积](https://leetcode.cn/problems/maximum-product-of-three-elements-after-one-replacement/solutions/4063459/yi-ci-ti-huan-hou-de-san-yuan-su-zui-da-acksh/)

#### 方法一：贪心

**思路与算法**

替换值以及原数组中每个元素的绝对值都不超过 $10^5$。按最终选中的三个元素是否包含替换后的值，分两种情况讨论。

1. 三个元素都来自原数组。设它们为 $a$、$b$、$c$，由 $\vert c\vert \le 10^5$ 有 $a\times b\times c\le \vert a\times b\times c\vert \le 10^5\times \vert a\times b\vert$。
2. 三个元素中包含替换后的值。记另外两个元素的乘积为 $P$。当 $P>0$ 时把替换值取为 $10^5$，当 $P<0$ 时取为 $-10^5$，当 $P=0$ 时乘积为 $0$，因此该情形的最大乘积为 $10^5\times \vert P\vert$。

两种情况的乘积都不超过 $10^5$ 乘以任意两个不同元素之积的绝对值的最大值。另一方面，由于 $n\ge 3$，任意一对下标之外都还有第三个下标可以替换。取绝对值乘积最大的那一对，并把第三个位置替换为与该乘积同号的 $\pm 10^5$，就能取到这个上界，所以一次替换后的三元素最大乘积为：

$$10^5\times\mathop{max}_{j\ne k}\vert nums[j]\times nums[k]\vert .$$

$\vert a\times b\vert =\vert a\vert \times \vert b\vert$，因此绝对值乘积最大的一对就是绝对值最大的两个元素。一次遍历中用 $mx$ 和 $mx2$ 维护绝对值的最大值与次大值，答案即为 $10^5\times mx\times mx2$。

**代码**

```C++
class Solution {
public:
    long long maxProduct(vector<int>& nums) {
        long long mx = 0;
        long long mx2 = 0;
        for (int x : nums) {
            long long v = abs(x);
            if (v > mx) {
                mx2 = mx;
                mx = v;
            } else if (v > mx2) {
                mx2 = v;
            }
        }
        return mx * mx2 * 100000LL;
    }
};
```

```Go
func maxProduct(nums []int) int64 {
	mx := 0
	mx2 := 0
	for _, x := range nums {
		if x < 0 {
			x = -x
		}
		if x > mx {
			mx2 = mx
			mx = x
		} else if x > mx2 {
			mx2 = x
		}
	}
	return int64(mx) * int64(mx2) * 100000
}
```

```Python
class Solution:
    def maxProduct(self, nums: List[int]) -> int:
        mx = 0
        mx2 = 0
        for x in nums:
            x = abs(x)
            if x > mx:
                mx2 = mx
                mx = x
            elif x > mx2:
                mx2 = x
        return mx * mx2 * 100000
```

```Java
class Solution {
    public long maxProduct(int[] nums) {
        long mx = 0;
        long mx2 = 0;
        for (int x : nums) {
            long v = Math.abs((long) x);
            if (v > mx) {
                mx2 = mx;
                mx = v;
            } else if (v > mx2) {
                mx2 = v;
            }
        }
        return mx * mx2 * 100000L;
    }
}
```

```TypeScript
function maxProduct(nums: number[]): number {
    let mx = 0;
    let mx2 = 0;
    for (const x of nums) {
        const v = Math.abs(x);
        if (v > mx) {
            mx2 = mx;
            mx = v;
        } else if (v > mx2) {
            mx2 = v;
        }
    }
    return mx * mx2 * 100000;
}
```

```JavaScript
var maxProduct = function(nums) {
    let mx = 0;
    let mx2 = 0;
    for (const x of nums) {
        const v = Math.abs(x);
        if (v > mx) {
            mx2 = mx;
            mx = v;
        } else if (v > mx2) {
            mx2 = v;
        }
    }
    return mx * mx2 * 100000;
};
```

```CSharp
public class Solution {
    public long MaxProduct(int[] nums) {
        long mx = 0;
        long mx2 = 0;
        foreach (int x in nums) {
            long v = Math.Abs((long) x);
            if (v > mx) {
                mx2 = mx;
                mx = v;
            } else if (v > mx2) {
                mx2 = v;
            }
        }
        return mx * mx2 * 100000L;
    }
}
```

```C
long long maxProduct(int* nums, int numsSize) {
    long long mx = 0;
    long long mx2 = 0;
    for (int i = 0; i < numsSize; i++) {
        long long v = nums[i] < 0 ? -(long long) nums[i] : (long long) nums[i];
        if (v > mx) {
            mx2 = mx;
            mx = v;
        } else if (v > mx2) {
            mx2 = v;
        }
    }
    return mx * mx2 * 100000;
}
```

```Rust
impl Solution {
    pub fn max_product(nums: Vec<i32>) -> i64 {
        let mut mx = 0i64;
        let mut mx2 = 0i64;
        for &x in nums.iter() {
            let v = (x as i64).abs();
            if v > mx {
                mx2 = mx;
                mx = v;
            } else if v > mx2 {
                mx2 = v;
            }
        }
        mx * mx2 * 100000
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是数组 $nums$ 的长度。只需要遍历数组一次。
- 空间复杂度：$O(1)$。只需要常数个额外变量。

#### 方法二：按绝对值排序

**思路与算法**

由方法一可知，答案等于 $10^5$ 乘以绝对值最大的两个元素。将 $nums$ 按绝对值从大到小排序后，$nums[0]$ 与 $nums[1]$ 就是这两个元素，答案为 $10^5\times \vert nums[0]\vert \times \vert nums[1]\vert$。

**代码**

```C++
class Solution {
public:
    long long maxProduct(vector<int>& nums) {
        sort(nums.begin(), nums.end(), [](int a, int b) {
            return abs(a) > abs(b);
        });
        return 100000LL * abs(nums[0]) * abs(nums[1]);
    }
};
```

```Go
func maxProduct(nums []int) int64 {
	sort.Slice(nums, func(i, j int) bool {
		return abs(nums[i]) > abs(nums[j])
	})
	return int64(abs(nums[0])) * int64(abs(nums[1])) * 100000
}

func abs(x int) int {
	if x < 0 {
		return -x
	}
	return x
}
```

```Python
class Solution:
    def maxProduct(self, nums: List[int]) -> int:
        nums.sort(key=abs, reverse=True)
        return abs(nums[0]) * abs(nums[1]) * 100000
```

```Java
class Solution {
    public long maxProduct(int[] nums) {
        Integer[] arr = new Integer[nums.length];
        for (int i = 0; i < nums.length; i++) {
            arr[i] = nums[i];
        }
        Arrays.sort(arr, (a, b) -> Math.abs(b) - Math.abs(a));
        return 100000L * Math.abs((long) arr[0]) * Math.abs((long) arr[1]);
    }
}
```

```TypeScript
function maxProduct(nums: number[]): number {
    nums.sort((a, b) => Math.abs(b) - Math.abs(a));
    return Math.abs(nums[0]) * Math.abs(nums[1]) * 100000;
}
```

```JavaScript
var maxProduct = function(nums) {
    nums.sort((a, b) => Math.abs(b) - Math.abs(a));
    return Math.abs(nums[0]) * Math.abs(nums[1]) * 100000;
};
```

```CSharp
public class Solution {
    public long MaxProduct(int[] nums) {
        Array.Sort(nums, (a, b) => Math.Abs(b).CompareTo(Math.Abs(a)));
        return 100000L * Math.Abs((long) nums[0]) * Math.Abs((long) nums[1]);
    }
}
```

```C
static int cmpAbsDesc(const void* a, const void* b) {
    int x = *(const int*) a;
    int y = *(const int*) b;
    int ax = x < 0 ? -x : x;
    int ay = y < 0 ? -y : y;
    return ay - ax;
}

long long maxProduct(int* nums, int numsSize) {
    qsort(nums, numsSize, sizeof(int), cmpAbsDesc);
    long long a = nums[0] < 0 ? -(long long) nums[0] : (long long) nums[0];
    long long b = nums[1] < 0 ? -(long long) nums[1] : (long long) nums[1];
    return a * b * 100000;
}
```

```Rust
impl Solution {
    pub fn max_product(mut nums: Vec<i32>) -> i64 {
        nums.sort_by_key(|&x| -(x as i64).abs());
        let a = (nums[0] as i64).abs();
        let b = (nums[1] as i64).abs();
        a * b * 100000
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\log n)$，其中 $n$ 是数组 $nums$ 的长度。对 $nums$ 排序需要 $O(n\log n)$ 时间。
- 空间复杂度：$O(\log n)$，即为对 $nums$ 排序所需的空间$。
