### [照亮道路的最少灯泡数](https://leetcode.cn/problems/minimum-lights-to-illuminate-a-road/solutions/4068352/zhao-liang-dao-lu-de-zui-shao-deng-pao-s-5u1s/?envType=problem-list-v2&envId=04xjKEs9)

#### 方法一：差分 + 贪心

**思路与算法**

设道路长度为 $n$。根据题意，这条道路上会有一些灯泡，可以照亮以位置 $i$ 为中心、$lights[i]$ 为半径的区间。目标是使用尽可能少的额外灯泡覆盖所有未被照亮的位置，这些额外的灯泡的照亮半径固定为 $1$。

显然，已经被照亮的位置无需被再次覆盖，我们只需要处理**所有未照亮的极大连续区间**。同时，本题还有一个重要性质：新增的额外灯泡照亮半径**固定**为 $1$，而原有的灯泡照亮半径**至少**为 $1$。这意味着，新增灯泡不可能在跨过原有照亮区间的同时还能覆盖两侧的未照亮位置；也就不存在某个灯泡能跨越式覆盖区间并贡献答案的情况。因此，我们可以先找出所有未被照亮的连续区间，再独立计算这些区间所需的最少额外灯泡数量。

为了寻找未被照亮的区间，本质上我们需要对若干区间进行覆盖标记，再逐个查询每个位置，判断其是否至少被一个区间覆盖。这类问题通常可以用**差分**解决。

我们创建一个长度为 $n+1$ 的差分数组 $diff$。对于每个现有灯泡（$lights[i]>0$），记照明范围 $v=lights[i]$，照亮区域按题意截断到 $[0,n)$ 内，记为左闭右开区间 $[l,r)$，其中 $l=max(0,i-v)$，$r=min(n,i+v+1)$。随后，将 $diff[l]$ 加 $1$、diff[r] 减 $1$，以此记录该区间内的照明增量变化；计算完 $diff$ 数组后，对其求前缀和，即可得到照亮当前位置的灯泡数量。

在求前缀和的过程中，我们计算连续未照亮区间的长度 $len$，并在 $len$ 每次归零，也就是遇到已照亮位置的时候结算并更新答案。注意到这样实现时，连续的照亮区域会被连续结算多次，但是因为增量始终为 $0$，所以不影响最终答案。

为了方便计算，还可以在实现中引入**哨兵**机制。在道路末尾如果到 $n-1$ 为止还留有一段连续的未照亮区间，那么遍历结束退出循环后，我们还需要额外结算一次该区间。为此，可以在下标 $n$ 处人为定义新的照亮起点，令 $diff[n]=diff[n]+1$，并将遍历范围扩展为 $0\le i\le n$。此时由于到下标 $n$ 处的前缀和一定大于 $0$，循环结束前便会自动触发最后一段未照亮区间的结算。

最后考虑如何用最少的额外灯泡照亮一段长度为 $len$ 的区间。上面已经说明了各段区间可以独立计算，而且容易发现，每个灯泡至多能覆盖连续的 $3$ 个未照亮位置，灯泡在这个区间上的哪个位置并不重要，每一段只需贪心地从左到右按长度 $3$ 连续覆盖即可，该段所需的最少灯泡数即为 $\Big\lceil\dfrac{len}{3}\Big\rceil$。

累计所有区间所需的额外灯泡数量即为答案。

**代码**

```C++
class Solution {
public:
    int minLights(vector<int>& lights) {
        const int n = static_cast<int>(lights.size());
        vector<int> diff(n + 1, 0);

        for (int i = 0; i < n; ++i) {
            const int v = lights[i];
            if (v > 0) {
                ++diff[max(0, i - v)];
                --diff[min(n, i + v + 1)];
            }
        }
        ++diff[n];

        int isLit = 0, len = 0;
        int ans = 0;
        for (int i = 0; i <= n; ++i) {
            isLit += diff[i];

            if (isLit > 0) {
                ans += (len + 2) / 3;
                len = 0;
            } else {
                ++len;
            }
        }

        return ans;
    }
};
```

```Java
class Solution {
    public int minLights(int[] lights) {
        int n = lights.length;
        int[] diff = new int[n + 1];

        for (int i = 0; i < n; i++) {
            int v = lights[i];
            if (v > 0) {
                diff[Math.max(0, i - v)] += 1;
                diff[Math.min(n, i + v + 1)] -= 1;
            }
        }
        diff[n] += 1;

        int isLit = 0, len = 0;
        int ans = 0;
        for (int i = 0; i <= n; i++) {
            isLit += diff[i];

            if (isLit > 0) {
                ans += (len + 2) / 3;
                len = 0;
            } else {
                len++;
            }
        }

        return ans;
    }
}
```

```Python
class Solution:
    def minLights(self, lights: list[int]) -> int:
        n = len(lights)
        diff = [0] * (n + 1)

        for i, v in enumerate(lights):
            if v > 0:
                diff[max(0, i - v)] += 1
                diff[min(n, i + v + 1)] -= 1
        diff[n] += 1

        is_lit = 0
        seg_len = 0
        ans = 0
        for d in diff:
            is_lit += d

            if is_lit > 0:
                ans += (seg_len + 2) // 3
                seg_len = 0
            else:
                seg_len += 1

        return ans
```

```CSharp
public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] diff = new int[n + 1];

        for (int i = 0; i < n; i++) {
            int v = lights[i];
            if (v > 0) {
                diff[Math.Max(0, i - v)] += 1;
                diff[Math.Min(n, i + v + 1)] -= 1;
            }
        }
        diff[n] += 1;

        int isLit = 0, len = 0;
        int ans = 0;
        for (int i = 0; i <= n; i++) {
            isLit += diff[i];

            if (isLit > 0) {
                ans += (len + 2) / 3;
                len = 0;
            } else {
                len++;
            }
        }

        return ans;
    }
}
```

```Go
func minLights(lights []int) int {
	n := len(lights)
	diff := make([]int, n+1)

	for i, v := range lights {
		if v > 0 {
			diff[max(0, i-v)]++
			diff[min(n, i+v+1)]--
		}
	}
	diff[n]++

	isLit, segLen := 0, 0
	ans := 0
	for _, d := range diff {
		isLit += d

		if isLit > 0 {
			ans += (segLen + 2) / 3
			segLen = 0
		} else {
			segLen++
		}
	}

	return ans
}
```

```C
int minLights(int* lights, int lightsSize) {
    int n = lightsSize;
    int* diff = calloc((size_t)n + 1, sizeof(*diff));
    if (diff == NULL) {
        return 0;
    }

    for (int i = 0; i < n; i++) {
        int v = lights[i];
        if (v > 0) {
            int l = i - v > 0 ? i - v : 0;
            int r = i + v + 1 < n ? i + v + 1 : n;
            diff[l] += 1;
            diff[r] -= 1;
        }
    }
    diff[n] += 1;

    int isLit = 0, len = 0;
    int ans = 0;
    for (int i = 0; i <= n; i++) {
        isLit += diff[i];

        if (isLit > 0) {
            ans += (len + 2) / 3;
            len = 0;
        } else {
            len++;
        }
    }

    free(diff);
    return ans;
}
```

```JavaScript
var minLights = function (lights) {
    const n = lights.length;
    const diff = Array.from({ length: n + 1 }, () => 0);

    for (let i = 0; i < n; i++) {
        const v = lights[i];
        if (v > 0) {
            diff[Math.max(0, i - v)] += 1;
            diff[Math.min(n, i + v + 1)] -= 1;
        }
    }
    diff[n] += 1;

    let isLit = 0, len = 0;
    let ans = 0;
    for (let i = 0; i <= n; i++) {
        isLit += diff[i];

        if (isLit > 0) {
            ans += Math.ceil(len / 3);
            len = 0;
        } else {
            len++;
        }
    }

    return ans;
};
```

```TypeScript
function minLights(lights: number[]): number {
    const n = lights.length;
    const diff = Array.from({ length: n + 1 }, () => 0);

    for (let i = 0; i < n; i++) {
        const v = lights[i];
        if (v > 0) {
            diff[Math.max(0, i - v)] += 1;
            diff[Math.min(n, i + v + 1)] -= 1;
        }
    }
    diff[n] += 1;

    let isLit = 0, len = 0;
    let ans = 0;
    for (let i = 0; i <= n; i++) {
        isLit += diff[i];

        if (isLit > 0) {
            ans += Math.ceil(len / 3);
            len = 0;
        } else {
            len++;
        }
    }

    return ans;
};
```

```Rust
impl Solution {
    pub fn min_lights(lights: Vec<i32>) -> i32 {
        let n = lights.len();
        let mut diff = vec![0; n + 1];

        for (i, &v) in lights.iter().enumerate() {
            if v > 0 {
                let r = v as usize;
                diff[i.saturating_sub(r)] += 1;
                diff[(i + r + 1).min(n)] -= 1;
            }
        }
        diff[n] += 1;

        let mut is_lit = 0;
        let mut len = 0;
        let mut ans = 0;
        for d in diff {
            is_lit += d;

            if is_lit > 0 {
                ans += (len + 2) / 3;
                len = 0;
            } else {
                len += 1;
            }
        }

        ans
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n)$，其中 $n$ 是数组 $lights$ 的长度。构建差分数组并遍历更新答案均需要 $O(n)$。
- 空间复杂度：$O(n)$，长度为 $n+1$ 的差分数组 $diff$ 需要 $O(n)$ 的空间。
