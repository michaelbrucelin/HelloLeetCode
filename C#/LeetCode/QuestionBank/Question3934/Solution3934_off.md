### [最短唯一子数组](https://leetcode.cn/problems/smallest-unique-subarray/solutions/4057963/zui-duan-wei-yi-zi-shu-zu-by-leetcode-so-bvvx/)

#### 方法一：二分答案 + 滚动哈希

**前置知识**

本解法涉及「滚动哈希」，关于「滚动哈希」或「Rabin-Karp 算法」请参考「[1392\. 最长快乐前缀](https://leetcode.cn/problems/longest-happy-prefix/)」的 [官方题解](https://leetcode.cn/problems/longest-happy-prefix/solutions/172436/zui-chang-kuai-le-qian-zhui-by-leetcode-solution/) 或自行搜索，这里将不会具体展开实现细节。

**思路与算法**

虽然背景是整数数组，但本质上这是一道将字符串映射为数组的字符串题目，接下来要介绍的思路和解法，都与字符串的性质还有字符串算法强相关。

首先考虑暴力解法，我们可以 $O(n^2)$ 枚举每一个子数组，并使用哈希表来判断子数组是否出现过，从小到大遍历子数组便能找到答案。

为了优化暴力解法，我们需要观察到一个重要性质：所求子数组的存在性在子数组的长度上是**单调**的。换句话说，如果存在一个长度为 $k$ 的子数组，在整个数组中恰好出现一次，那么扩展该子数组得到的所有子数组也必然在原数组中恰好只出现一次。反之，如果当前长度下没有符合条件的子数组，那么所有小于这个长度的子数组也不可能恰好只出现一次。

因此，随着长度增加，一旦出现满足条件的子数组，更长的子数组也必然满足条件。我们便可以通过二分目标子数组的长度，将枚举子数组的复杂度降至 $O(n\log n)$，这便是二分答案的思想。

然后，还需要考虑子数组的哈希计算。因为我们需要保证哈希表中的元素是基于值相等的，而不是基于引用相等的；而计算一个容器视图的值哈希，必须要遍历其中的元素，时间复杂度将正比于子数组的长度，这样的时间复杂度本题是接受不了的。

不过，在从左到右计算哈希的过程中，我们可以观察到，大量的子数组其重叠部分反复参与了多次哈希计算，能否利用这个性质来优化呢？答案是肯定的，也就是用到前置知识中提到的「滚动哈希」。

滚动哈希是一种将连续序列映射为整数哈希值的方法。它的核心思想是将序列中的每个元素视为某个进制下的一位数字，以多项式的形式计算整个序列的哈希值。形式化的说，定义序列 $a=[a_0,a_1,\dots,a_{n-1}]$，选取一个基数 $B$ 和模数 $M$，则整个序列的哈希值可以表示为：

$$H(a)=\Big(\sum\limits_{i=0}^{n-1}a_i \cdot B^{n-1-i}\bigg)\bmod M$$

可以将其类比为十进制整数：例如，整数 $12345$ 可以视作数字序列 $[1,2,3,4,5]$。通过除法和取模运算，我们可以从中提取出连续的若干位，例如得到子序列 $[1,2,3]$ 对应的整数 $123$。滚动哈希利用了类似的性质，通过预先计算整个序列的前缀哈希值和基数的幂，我们可以利用前缀哈希值在 $O(1)$ 时间内计算出任意连续子序列的哈希值，而不必重新遍历子序列中的每个元素。

使用二分答案搜索子数组长度，再使用滚动哈希，从左到右计算等长度子数组的哈希，将哈希值存入普通的哈希表，判断是否有子数组是恰好出现一次，即可求解本题。

> 注：本题数据**不需要**使用双哈希防止碰撞。

**代码**

```C++
using ll = long long;

class Solution {
public:
    int smallestUniqueSubarray(vector<int>& nums) {
        constexpr ll MOD = 1000000007LL;
        constexpr ll BASE = 911382323LL;

        int n = (int)nums.size();
        vector<ll> h(n + 1);
        vector<ll> p(n + 1);
        p[0] = 1;

        // 计算 哈希前缀 + BASE 的幂次前缀
        for (int i = 0; i < n; ++i) {
            h[i + 1] = (h[i] * BASE + nums[i]) % MOD;
            p[i + 1] = p[i] * BASE % MOD;
        }

        auto check = [&](int len) {
            unordered_map<ll, int> cnt;
            cnt.reserve(n - len + 1);

            for (int l = 0; l + len <= n; ++l) {
                int r = l + len;

                ll key = (h[r] - h[l] * p[len] % MOD + MOD) % MOD;
                ++cnt[key];
            }

            for (auto& [key, times] : cnt) {
                if (times == 1) {
                    return true;
                }
            }
            return false;
        };

        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;

            if (check(mid)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }

        return lo;
    }
};
```

```Java
class Solution {
    public int smallestUniqueSubarray(int[] nums) {
        final long MOD = 1000000007L;
        final long BASE = 911382323L;

        int n = nums.length;
        long[] h = new long[n + 1];
        long[] p = new long[n + 1];
        p[0] = 1;

        // 计算哈希前缀 + BASE 的幂次前缀
        for (int i = 0; i < n; ++i) {
            h[i + 1] = (h[i] * BASE + nums[i]) % MOD;
            p[i + 1] = p[i] * BASE % MOD;
        }

        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (check(mid, n, h, p, MOD)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }

        return lo;
    }

    private boolean check(int len, int n, long[] h, long[] p, long MOD) {
        Map<Long, Integer> cnt = new HashMap<>();

        for (int l = 0; l + len <= n; ++l) {
            int r = l + len;
            long key = (h[r] - h[l] * p[len] % MOD + MOD) % MOD;
            cnt.merge(key, 1, Integer::sum);
        }

        for (int times : cnt.values()) {
            if (times == 1) {
                return true;
            }
        }
        return false;
    }
}
```

```Python
class Solution:
    def smallestUniqueSubarray(self, nums):
        MOD = 1000000007
        BASE = 911382323

        n = len(nums)
        h = [0] * (n + 1)
        p = [0] * (n + 1)
        p[0] = 1

        # 计算哈希前缀 + BASE 的幂次前缀
        for i in range(n):
            h[i + 1] = (h[i] * BASE + nums[i]) % MOD
            p[i + 1] = p[i] * BASE % MOD

        def check(length):
            cnt = {}
            for l in range(n - length + 1):
                r = l + length
                key = (h[r] - h[l] * p[length] % MOD + MOD) % MOD
                cnt[key] = cnt.get(key, 0) + 1

            for times in cnt.values():
                if times == 1:
                    return True
            return False

        lo, hi = 1, n
        while lo < hi:
            mid = lo + (hi - lo) // 2
            if check(mid):
                hi = mid
            else:
                lo = mid + 1

        return lo
```

```CSharp
public class Solution {
    public int SmallestUniqueSubarray(int[] nums) {
        const long MOD = 1000000007L;
        const long BASE = 911382323L;

        int n = nums.Length;
        long[] hash = new long[n + 1];
        long[] powers = new long[n + 1];
        powers[0] = 1;

        // 计算 哈希前缀 + BASE 的幂次前缀
        for (int i = 0; i < n; ++i) {
            hash[i + 1] = (hash[i] * BASE + nums[i]) % MOD;
            powers[i + 1] = powers[i] * BASE % MOD;
        }

        bool Check(int length) {
            var counts = new Dictionary<long, int>(n - length + 1);

            for (int left = 0; left + length <= n; ++left) {
                int right = left + length;

                long key = (hash[right] - hash[left] * powers[length] % MOD + MOD) % MOD;
                counts.TryGetValue(key, out int count);
                counts[key] = count + 1;
            }

            foreach (int times in counts.Values) {
                if (times == 1) {
                    return true;
                }
            }
            return false;
        }

        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;

            if (Check(mid)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }

        return lo;
    }
}

```

```Go
func smallestUniqueSubarray(nums []int) int {
    const MOD int64 = 1000000007
    const BASE int64 = 911382323

    n := len(nums)
    hash := make([]int64, n+1)
    powers := make([]int64, n+1)
    powers[0] = 1

    // 计算 哈希前缀 + BASE 的幂次前缀
    for i, num := range nums {
        hash[i+1] = (hash[i]*BASE + int64(num)) % MOD
        powers[i+1] = powers[i] * BASE % MOD
    }

    check := func(length int) bool {
        counts := make(map[int64]int, n-length+1)

        for left := 0; left+length <= n; left++ {
            right := left + length

            key := (hash[right] - hash[left]*powers[length]%MOD + MOD) % MOD
            counts[key]++
        }

        for _, times := range counts {
            if times == 1 {
                return true
            }
        }
        return false
    }

    lo, hi := 1, n
    for lo < hi {
        mid := lo + (hi-lo)/2

        if check(mid) {
            hi = mid
        } else {
            lo = mid + 1
        }
    }

    return lo
}
```

```C
typedef long long ll;

#define MOD 1000000007LL
#define BASE 911382323LL

typedef struct {
    ll key;
    int val;
    UT_hash_handle hh;
} HashItem;

static HashItem *hashFindItem(HashItem **obj, ll key) {
    HashItem *pEntry = NULL;
    HASH_FIND(hh, *obj, &key, sizeof(ll), pEntry);
    return pEntry;
}

static bool hashAddItem(HashItem **obj, ll key, int val) {
    if (hashFindItem(obj, key)) {
        return false;
    }
    HashItem *pEntry = (HashItem *)malloc(sizeof(HashItem));
    pEntry->key = key;
    pEntry->val = val;
    HASH_ADD(hh, *obj, key, sizeof(ll), pEntry);
    return true;
}

static int hashGetItem(HashItem **obj, ll key, int defaultVal) {
    HashItem *pEntry = hashFindItem(obj, key);
    if (!pEntry) {
        return defaultVal;
    }
    return pEntry->val;
}

static void hashFree(HashItem **obj) {
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, *obj, curr, tmp) {
        HASH_DEL(*obj, curr);
        free(curr);
    }
    *obj = NULL;
}

static bool check(int len, int n, ll *h, ll *p) {
    HashItem *cnt = NULL;

    for (int l = 0; l + len <= n; ++l) {
        int r = l + len;
        ll key = (h[r] - h[l] * p[len] % MOD + MOD) % MOD;

        HashItem *pEntry = hashFindItem(&cnt, key);
        if (pEntry) {
            pEntry->val++;
        } else {
            hashAddItem(&cnt, key, 1);
        }
    }

    bool found = false;
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, cnt, curr, tmp) {
        if (curr->val == 1) {
            found = true;
            break;
        }
    }

    hashFree(&cnt);
    return found;
}

int smallestUniqueSubarray(int *nums, int n) {
    ll *h = (ll *)calloc(n + 1, sizeof(ll));
    ll *p = (ll *)calloc(n + 1, sizeof(ll));
    p[0] = 1;

    // 计算哈希前缀 + BASE 的幂次前缀
    for (int i = 0; i < n; ++i) {
        h[i + 1] = (h[i] * BASE + nums[i]) % MOD;
        p[i + 1] = p[i] * BASE % MOD;
    }

    int lo = 1, hi = n;
    while (lo < hi) {
        int mid = lo + (hi - lo) / 2;
        if (check(mid, n, h, p)) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }

    free(h);
    free(p);
    return lo;
}
```

```JavaScript
var smallestUniqueSubarray = function (nums) {
    const n = nums.length;
    const MOD = 1000000007n;
    const BASE = 911382323n;

    const h = new Array(n + 1).fill(0n);
    const p = new Array(n + 1).fill(0n);
    p[0] = 1n;

    // 计算哈希前缀 + BASE 的幂次前缀
    for (let i = 0; i < n; ++i) {
        h[i + 1] = (h[i] * BASE + BigInt(nums[i])) % MOD;
        p[i + 1] = (p[i] * BASE) % MOD;
    }

    const check = (len) => {
        const cnt = new Map();

        for (let l = 0; l + len <= n; ++l) {
            const r = l + len;
            const key = (h[r] - ((h[l] * p[len]) % MOD) + MOD) % MOD;
            cnt.set(key, (cnt.get(key) ?? 0) + 1);
        }

        for (const times of cnt.values()) {
            if (times === 1) {
                return true;
            }
        }
        return false;
    };

    let lo = 1;
    let hi = n;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);

        if (check(mid)) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }

    return lo;
}
```

```TypeScript
function smallestUniqueSubarray(nums: number[]): number {
    const n = nums.length;
    const MOD = 1000000007n;
    const BASE = 911382323n;
    const h: bigint[] = new Array(n + 1).fill(0n);
    const p: bigint[] = new Array(n + 1).fill(0n);
    p[0] = 1n;

    // 计算哈希前缀 + BASE 的幂次前缀
    for (let i = 0; i < n; ++i) {
        h[i + 1] = (h[i] * BASE + BigInt(nums[i])) % MOD;
        p[i + 1] = (p[i] * BASE) % MOD;
    }

    const check = (len: number): boolean => {
        const cnt = new Map<bigint, number>();

        for (let l = 0; l + len <= n; ++l) {
            const r = l + len;
            const key = (h[r] - ((h[l] * p[len]) % MOD) + MOD) % MOD;
            cnt.set(key, (cnt.get(key) ?? 0) + 1);
        }

        for (const times of cnt.values()) {
            if (times === 1) {
                return true;
            }
        }
        return false;
    };

    let lo = 1;
    let hi = n;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        if (check(mid)) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }

    return lo;
}
```

```Rust
impl Solution {
    pub fn smallest_unique_subarray(nums: Vec<i32>) -> i32 {
        const MOD: i64 = 1_000_000_007;
        const BASE: i64 = 911_382_323;

        let n = nums.len();
        let mut hash = vec![0_i64; n + 1];
        let mut powers = vec![0_i64; n + 1];
        powers[0] = 1;

        // 计算 哈希前缀 + BASE 的幂次前缀
        for (i, &num) in nums.iter().enumerate() {
            hash[i + 1] = (hash[i] * BASE + i64::from(num)) % MOD;
            powers[i + 1] = powers[i] * BASE % MOD;
        }

        let check = |length: usize| -> bool {
            let mut counts = std::collections::HashMap::with_capacity(n - length + 1);

            for left in 0..=n - length {
                let right = left + length;

                let key = (hash[right] - hash[left] * powers[length] % MOD + MOD) % MOD;
                *counts.entry(key).or_insert(0_usize) += 1;
            }

            counts.values().any(|&times| times == 1)
        };

        let (mut lo, mut hi) = (1, n);
        while lo < hi {
            let mid = lo + (hi - lo) / 2;

            if check(mid) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }

        lo as i32
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\log n)$，其中 $n$ 是 $nums$ 的长度。预处理哈希前缀需要 $O(n)$；二分枚举子数组长度需要 $O(\log n)$；每次枚举至多 $n$ 个子数组，利用滚动哈希在 $O(1)$ 时间内计算哈希值，并使用哈希表统计出现次数，故每次二分答案需要 $O(n)$ 的时间检查。总时间复杂度为 $O(n\log n)$。
- 空间复杂度：$O(n)$。前缀哈希数组和基数幂数组均需要 $O(n)$ 的空间，每次检查使用的哈希表最多存储 $O(n)$ 个值。

#### 方法二：后缀数组

**前置知识**

本解法为超纲内容，因此只会介绍其算法的基本原理和思想，并略过算法实现中的进阶处理。详细资料可以参考「[后缀数组](https://leetcode.cn/link/?target=https%3A%2F%2Foi-wiki.org%2Fstring%2Fsa%2F)」。

**思路与算法**

本题可以使用「后缀数组」求解，所谓后缀数组，就是将 $nums$ 的所有位置的后缀取出来，按字典序排序得到的数组，数组中存放的是该后缀起始位置的下标。我们举一个例子来说明，设：

$$nums=[1,2,1,2,1]$$

首先，枚举所有后缀：

![](./assets/img/Solution3934_off_2_01.webp)

将这些后缀按照字典序从小到大排序：

![](./assets/img/Solution3934_off_2_02.webp)

因此，得到后缀数组 $sa$ 如下：

$$sa=[4,2,0,3,1]$$

接下来，我们需要求出每一个后缀和其他后缀的**最长公共前缀**。可能有的读者会疑惑：本来只是需要寻找重复子数组，为什么要转换成看起来更加复杂的，在一组后缀里面找共同前缀的问题呢？

实际上，任意子数组都可以看作**某个后缀的前缀**。例如，对于数组 $[1,2,3,1,2]$，子数组 $[2,3]$ 就是从下标 $1$ 开始的后缀 $[2,3,1,2]$ 的前缀。因此这样转换后，问题至少并没有变的更加复杂；同时，在寻找最长共同前缀的过程中，我们就已经避免了对较短的重复子数组进行多次计算。再从时间复杂度的角度观察，假设我们枚举每一对子数组并两两比较，那么我们需要的时间复杂度是整整 O(n5)！而仅仅是朴素的将问题转换为寻找后缀的共同前缀，也仅仅需要 $O(n2)$ 遍历后缀然后再用 $O(n)$ 去比较即可，因为更小的重复子数组已经在我们计算前缀的时候算过了。

因此，判断一个子数组是否重复出现，就等价于判断它是否同时是多个不同后缀的前缀。换句话说，如果一个子数组出现了至少两次，那么一定存在两个不同的后缀，它们的公共前缀包含这个子数组。

此时就可以用上后缀数组的一个重要性质：**字典序相邻的后缀，可以用来确定某个后缀与其他所有后缀的最长公共前缀长度**。可以朴素的理解：字典序上相邻的后缀，一定是在前缀部分重合度最高的。因此，我们实际上只需要计算所有字典序相邻的后缀间的最长公共前缀，即最终求解使用的 $lcp$ 数组。其中，$lcp[i]$ 表示后缀数组中第 $i$ 个后缀与第 $i-1$ 个后缀的最长公共前缀的长度。

继续以 $nums=[1,2,1,2,1]$ 举例，我们依次计算相邻两个后缀之间的最长公共前缀：

![](./assets/img/Solution3934_off_2_03.webp)

因此，最终得到的 $lcp$ 为：

$$lcp=[0,1,3,0,2]$$

之后，遍历后缀数组，计算当前后缀与其他后缀的最长公共前缀，将其长度加 $1$，就能得到该后缀对应的最短唯一子数组长度。这是因为，如果某个后缀与其他后缀的最长公共前缀长度为 $L$，那么长度为 $L+1$ 的前缀必然不可能在任何其他后缀中出现，即在整个数组中恰好出现一次。

每个后缀与其余后缀的最长公共前缀可以根据相邻的 $lcp$ 直接求出。即对于后缀数组中的第 $i$ 个后缀，有：

$$L_i=max(lcp[i],lcp[i+1])$$

这本质上是在比较第 $i$ 个后缀与字典序上相邻的后缀 $i-1$ 还有后缀 $i+1$ 的公共前缀长度。

枚举所有后缀，取满足 $L_i$ 的最小值，即可得到答案。

> 注：以上思路的朴素算法实现不足以通过此题，还需要结合多种进阶算法的优化，请读者自行学习掌握。本解法使用的是倍增法构造 $sa$ 配合计数排序优化，再结合 $Kasai$ 算法求解 $lcp$ 的实现。

**代码**

```C++
class Solution {
public:
    int smallestUniqueSubarray(vector<int>& nums) {
        int n = (int)nums.size();

        vector<int> sa(n), rank(nums.begin(), nums.end());
        vector<int> nextRank(n);

        iota(sa.begin(), sa.end(), 0);

        // 倍增构造排序后的后缀数组
        int maxRank = *max_element(nums.begin(), nums.end());
        vector<int> temp(n), cnt(std::max(n + 1, maxRank + 2));

        auto counting_sort = [&](auto get_key) {
            fill(cnt.begin(), cnt.end(), 0);

            for (int i : sa) {
                ++cnt[get_key(i)];
            }

            for (int i = 1; i <= maxRank + 1; ++i) {
                cnt[i] += cnt[i - 1];
            }

            for (int p = n - 1; p >= 0; --p) {
                int i = sa[p];
                temp[--cnt[get_key(i)]] = i;
            }

            sa.swap(temp);
        };

        for (int k = 1; k < n; k <<= 1) {
            auto get_rank = [&](int i) -> pair<int, int> {
                return {rank[i], i + k < n ? rank[i + k] : -1};
            };

            // 先按第二关键字排序，再按第一关键字稳定排序
            counting_sort([&](int i) { return get_rank(i).second + 1; });
            counting_sort([&](int i) { return get_rank(i).first + 1; });

            nextRank[sa[0]] = 0;

            // 给排序后的新后缀分配排名
            for (int i = 1; i < n; ++i) {
                auto rx = get_rank(sa[i - 1]), ry = get_rank(sa[i]);
                nextRank[sa[i]] = nextRank[sa[i - 1]] + (rx != ry);
            }

            rank.swap(nextRank);
            maxRank = rank[sa.back()];

            // n 个后缀有 n 个排名，排名各不相同，说明排序完毕
            if (maxRank == n - 1) {
                break;
            }
        }

        // Kasai 算法构造 LCP
        vector<int> pos(n), lcp(n, 0);
        for (int i = 0; i < n; ++i) {
            pos[sa[i]] = i;
        }

        int h = 0;
        for (int i = 0; i < n; ++i) {
            if (pos[i] == 0) {
                h = 0;
                continue;
            }

            int j = sa[pos[i] - 1];
            while (i + h < n && j + h < n && nums[i + h] == nums[j + h]) {
                ++h;
            }

            lcp[pos[i]] = h;

            if (h > 0) {
                --h;
            }
        }

        int answer = n;
        for (int i = 0; i < n; ++i) {
            int next = (i + 1 < n ? lcp[i + 1] : 0);

            int need = std::max(lcp[i], next) + 1;
            if (sa[i] + need - 1 < n) {
                answer = std::min(answer, need);
            }
        }

        return answer;
    }
};
```

```Java
class Solution {
    public int smallestUniqueSubarray(int[] nums) {
        int n = nums.length;

        int[] sa = new int[n];
        int[] rank = new int[n];
        int[] nextRank = new int[n];
        int[] temp = new int[n];

        for (int i = 0; i < n; ++i) {
            sa[i] = i;
            rank[i] = nums[i];
        }

        int maxRank = 0;
        for (int x : nums) {
            maxRank = Math.max(maxRank, x);
        }

        int cntSize = Math.max(n + 1, maxRank + 2);
        int[] cnt = new int[cntSize];

        for (int k = 1; k < n; k <<= 1) {
            final int kk = k;
            // 先按第二关键字排序
            Arrays.fill(cnt, 0);
            for (int i : sa) {
                int key = (i + kk < n ? rank[i + kk] : -1) + 1;
                ++cnt[key];
            }
            for (int i = 1; i <= maxRank + 1; ++i) cnt[i] += cnt[i - 1];
            for (int p = n - 1; p >= 0; --p) {
                int i = sa[p];
                int key = (i + kk < n ? rank[i + kk] : -1) + 1;
                temp[--cnt[key]] = i;
            }
            int[] swap = sa; sa = temp; temp = swap;

            // 再按第一关键字稳定排序
            Arrays.fill(cnt, 0);
            for (int i : sa) {
                int key = rank[i] + 1;
                ++cnt[key];
            }
            for (int i = 1; i <= maxRank + 1; ++i) {
                cnt[i] += cnt[i - 1];
            }
            for (int p = n - 1; p >= 0; --p) {
                int i = sa[p];
                int key = rank[i] + 1;
                temp[--cnt[key]] = i;
            }
            swap = sa; sa = temp; temp = swap;

            nextRank[sa[0]] = 0;
            for (int i = 1; i < n; ++i) {
                int a = sa[i - 1], b = sa[i];
                int ax = rank[a], ay = (a + kk < n ? rank[a + kk] : -1);
                int bx = rank[b], by = (b + kk < n ? rank[b + kk] : -1);
                nextRank[b] = nextRank[a] + ((ax != bx || ay != by) ? 1 : 0);
            }

            int[] t = rank; rank = nextRank; nextRank = t;
            maxRank = rank[sa[n - 1]];

            if (maxRank == n - 1) {
                break;
            }
        }

        // Kasai LCP
        int[] pos = new int[n];
        int[] lcp = new int[n];
        for (int i = 0; i < n; ++i) pos[sa[i]] = i;

        int h = 0;
        for (int i = 0; i < n; ++i) {
            if (pos[i] == 0) {
                h = 0;
                continue;
            }
            int j = sa[pos[i] - 1];
            while (i + h < n && j + h < n && nums[i + h] == nums[j + h]) {
                ++h;
            }
            lcp[pos[i]] = h;
            if (h > 0) {
                --h;
            }
        }

        int answer = n;
        for (int i = 0; i < n; ++i) {
            int next = (i + 1 < n ? lcp[i + 1] : 0);
            int need = Math.max(lcp[i], next) + 1;
            if (sa[i] + need - 1 < n) {
                answer = Math.min(answer, need);
            }
        }

        return answer;
    }
}
```

```Python
class Solution:
    def smallestUniqueSubarray(self, nums):
        n = len(nums)

        # 初始离散化排名
        uniq = sorted(set(nums))
        comp = {v: i for i, v in enumerate(uniq)}
        rank = [comp[x] for x in nums]
        max_rank = len(uniq) - 1

        sa = list(range(n))
        tmp = [0] * n
        cnt = [0] * max(n + 1, max_rank + 2)

        k = 1
        while k < n:
            # 先按第二关键字排序，再按第一关键字稳定排序
            for i in range(max_rank + 2):
                cnt[i] = 0
            for i in sa:
                key = (rank[i + k] if i + k < n else -1) + 1
                cnt[key] += 1
            for i in range(1, max_rank + 2):
                cnt[i] += cnt[i - 1]
            for p in range(n - 1, -1, -1):
                i = sa[p]
                key = (rank[i + k] if i + k < n else -1) + 1
                cnt[key] -= 1
                tmp[cnt[key]] = i
            sa, tmp = tmp, sa

            # 按第一关键字稳定排序
            for i in range(max_rank + 2):
                cnt[i] = 0
            for i in sa:
                key = rank[i] + 1
                cnt[key] += 1
            for i in range(1, max_rank + 2):
                cnt[i] += cnt[i - 1]
            for p in range(n - 1, -1, -1):
                i = sa[p]
                key = rank[i] + 1
                cnt[key] -= 1
                tmp[cnt[key]] = i
            sa, tmp = tmp, sa

            tmp[sa[0]] = 0
            new_max = 0
            for idx in range(1, n):
                prev, cur = sa[idx - 1], sa[idx]
                a1 = rank[prev]
                a2 = rank[prev + k] if prev + k < n else -1
                b1 = rank[cur]
                b2 = rank[cur + k] if cur + k < n else -1
                if a1 != b1 or a2 != b2:
                    new_max += 1
                tmp[cur] = new_max
            rank, tmp = tmp, rank
            max_rank = new_max

            if max_rank == n - 1:
                break
            k <<= 1

        # Kasai LCP
        pos = [0] * n
        for i in range(n):
            pos[sa[i]] = i

        lcp = [0] * n
        h = 0
        for i in range(n):
            pi = pos[i]
            if pi == 0:
                h = 0
                continue
            j = sa[pi - 1]
            while i + h < n and j + h < n and nums[i + h] == nums[j + h]:
                h += 1
            lcp[pi] = h
            if h:
                h -= 1

        answer = n
        for i in range(n):
            nxt = lcp[i + 1] if i + 1 < n else 0
            need = max(lcp[i], nxt) + 1
            if sa[i] + need <= n and need < answer:
                answer = need

        return answer
```

```CSharp
public class Solution {
    public int SmallestUniqueSubarray(int[] nums) {
        int n = nums.Length;

        int[] sa = new int[n];
        int[] rank = new int[n];
        int[] nextRank = new int[n];

        int maxRank = 0;
        for (int i = 0; i < n; ++i) {
            sa[i] = i;
            rank[i] = nums[i];
            maxRank = Math.Max(maxRank, rank[i]);
        }

        // 倍增构造排序后的后缀数组
        int[] temp = new int[n];
        int[] cnt = new int[Math.Max(n + 1, maxRank + 2)];

        void CountingSort(Func<int, int> getKey) {
            Array.Clear(cnt, 0, maxRank + 2);

            foreach (int i in sa) {
                ++cnt[getKey(i)];
            }

            for (int i = 1; i <= maxRank + 1; ++i) {
                cnt[i] += cnt[i - 1];
            }

            for (int p = n - 1; p >= 0; --p) {
                int i = sa[p];
                temp[--cnt[getKey(i)]] = i;
            }

            (sa, temp) = (temp, sa);
        }

        for (int k = 1; k < n; k <<= 1) {
            // 先按第二关键字排序，再按第一关键字稳定排序
            CountingSort(i => i + k < n ? rank[i + k] + 1 : 0);
            CountingSort(i => rank[i] + 1);

            nextRank[sa[0]] = 0;

            // 给排序后的新后缀分配排名
            for (int i = 1; i < n; ++i) {
                int x = sa[i - 1], y = sa[i];
                int rx = x + k < n ? rank[x + k] : -1;
                int ry = y + k < n ? rank[y + k] : -1;

                nextRank[y] = nextRank[x] + (rank[x] != rank[y] || rx != ry ? 1 : 0);
            }

            (rank, nextRank) = (nextRank, rank);
            maxRank = rank[sa[n - 1]];

            // n 个后缀有 n 个排名，排名各不相同，说明排序完毕
            if (maxRank == n - 1) {
                break;
            }
        }

        // Kasai 算法构造 LCP
        int[] pos = new int[n];
        int[] lcp = new int[n];
        for (int i = 0; i < n; ++i) {
            pos[sa[i]] = i;
        }

        int h = 0;
        for (int i = 0; i < n; ++i) {
            if (pos[i] == 0) {
                h = 0;
                continue;
            }

            int j = sa[pos[i] - 1];
            while (i + h < n && j + h < n && nums[i + h] == nums[j + h]) {
                ++h;
            }

            lcp[pos[i]] = h;

            if (h > 0) {
                --h;
            }
        }

        int answer = n;
        for (int i = 0; i < n; ++i) {
            int next = i + 1 < n ? lcp[i + 1] : 0;

            int need = Math.Max(lcp[i], next) + 1;
            if (sa[i] + need <= n) {
                answer = Math.Min(answer, need);
            }
        }

        return answer;
    }
}
```

```Go
func smallestUniqueSubarray(nums []int) int {
    n := len(nums)

    sa := make([]int, n)
    rank := make([]int, n)
    nextRank := make([]int, n)

    maxRank := 0
    for i, num := range nums {
        sa[i] = i
        rank[i] = num
        maxRank = max(maxRank, num)
    }

    // 倍增构造排序后的后缀数组
    temp := make([]int, n)
    cnt := make([]int, max(n+1, maxRank+2))

    countingSort := func(getKey func(int) int) {
        clear(cnt[:maxRank+2])

        for _, i := range sa {
            cnt[getKey(i)]++
        }

        for i := 1; i <= maxRank+1; i++ {
            cnt[i] += cnt[i-1]
        }

        for p := n - 1; p >= 0; p-- {
            i := sa[p]
            key := getKey(i)
            cnt[key]--
            temp[cnt[key]] = i
        }

        sa, temp = temp, sa
    }

    for k := 1; k < n; k <<= 1 {
        // 先按第二关键字排序，再按第一关键字稳定排序
        countingSort(func(i int) int {
            if i+k < n {
                return rank[i+k] + 1
            }
            return 0
        })
        countingSort(func(i int) int {
            return rank[i] + 1
        })

        nextRank[sa[0]] = 0

        // 给排序后的新后缀分配排名
        for i := 1; i < n; i++ {
            x, y := sa[i-1], sa[i]
            rx, ry := -1, -1
            if x+k < n {
                rx = rank[x+k]
            }
            if y+k < n {
                ry = rank[y+k]
            }

            nextRank[y] = nextRank[x]
            if rank[x] != rank[y] || rx != ry {
                nextRank[y]++
            }
        }

        rank, nextRank = nextRank, rank
        maxRank = rank[sa[n-1]]

        // n 个后缀有 n 个排名，排名各不相同，说明排序完毕
        if maxRank == n-1 {
            break
        }
    }

    // Kasai 算法构造 LCP
    pos := make([]int, n)
    lcp := make([]int, n)
    for i, index := range sa {
        pos[index] = i
    }

    h := 0
    for i := 0; i < n; i++ {
        if pos[i] == 0 {
            h = 0
            continue
        }

        j := sa[pos[i]-1]
        for i+h < n && j+h < n && nums[i+h] == nums[j+h] {
            h++
        }

        lcp[pos[i]] = h

        if h > 0 {
            h--
        }
    }

    answer := n
    for i := 0; i < n; i++ {
        next := 0
        if i+1 < n {
            next = lcp[i+1]
        }

        need := max(lcp[i], next) + 1
        if sa[i]+need <= n {
            answer = min(answer, need)
        }
    }

    return answer
}
```

```C
int smallestUniqueSubarray(int *nums, int n) {
    int *sa = (int *)malloc(sizeof(int) * n);
    int *rank = (int *)malloc(sizeof(int) * n);
    int *nextRank = (int *)malloc(sizeof(int) * n);
    int *temp = (int *)malloc(sizeof(int) * n);

    for (int i = 0; i < n; ++i) {
        sa[i] = i;
        rank[i] = nums[i];
    }

    int maxRank = 0;
    for (int i = 0; i < n; ++i) {
        if (nums[i] > maxRank) {
            maxRank = nums[i];
        }
    }

    int cntSize = n + 1 > maxRank + 2 ? n + 1 : maxRank + 2;
    int *cnt = (int *)malloc(sizeof(int) * cntSize);

    for (int k = 1; k < n; k <<= 1) {
        // 第一轮：按第二关键字 (rank[i+k] 或 -1) 计数排序
        memset(cnt, 0, sizeof(int) * cntSize);
        for (int p = 0; p < n; ++p) {
            int i = sa[p];
            int key = (i + k < n ? rank[i + k] : -1) + 1;
            ++cnt[key];
        }
        for (int i = 1; i <= maxRank + 1; ++i) {
            cnt[i] += cnt[i - 1];
        }
        for (int p = n - 1; p >= 0; --p) {
            int i = sa[p];
            int key = (i + k < n ? rank[i + k] : -1) + 1;
            temp[--cnt[key]] = i;
        }
        int *sw = sa; sa = temp; temp = sw;

        // 第二轮：按第一关键字 rank[i] 稳定排序
        memset(cnt, 0, sizeof(int) * cntSize);
        for (int p = 0; p < n; ++p) {
            int i = sa[p];
            int key = rank[i] + 1;
            ++cnt[key];
        }
        for (int i = 1; i <= maxRank + 1; ++i) {
            cnt[i] += cnt[i - 1];
        }
        for (int p = n - 1; p >= 0; --p) {
            int i = sa[p];
            int key = rank[i] + 1;
            temp[--cnt[key]] = i;
        }
        sw = sa; sa = temp; temp = sw;

        nextRank[sa[0]] = 0;
        for (int i = 1; i < n; ++i) {
            int a = sa[i - 1], b = sa[i];
            int ax = rank[a], ay = (a + k < n ? rank[a + k] : -1);
            int bx = rank[b], by = (b + k < n ? rank[b + k] : -1);
            nextRank[b] = nextRank[a] + ((ax != bx || ay != by) ? 1 : 0);
        }

        sw = rank; rank = nextRank; nextRank = sw;
        maxRank = rank[sa[n - 1]];

        if (maxRank == n - 1) {
            break;
        }
    }

    // Kasai LCP
    int *pos = (int *)calloc(n, sizeof(int));
    int *lcp = (int *)calloc(n, sizeof(int));
    for (int i = 0; i < n; ++i) {
        pos[sa[i]] = i;
    }
    int h = 0;
    for (int i = 0; i < n; ++i) {
        if (pos[i] == 0) {
            h = 0;
            continue;
        }
        int j = sa[pos[i] - 1];
        while (i + h < n && j + h < n && nums[i + h] == nums[j + h]) {
            ++h;
        }
        lcp[pos[i]] = h;
        if (h > 0) {
            --h;
        }
    }

    int answer = n;
    for (int i = 0; i < n; ++i) {
        int nxt = (i + 1 < n ? lcp[i + 1] : 0);
        int need = (lcp[i] > nxt ? lcp[i] : nxt) + 1;
        if (sa[i] + need - 1 < n) {
            answer = answer < need ? answer : need;
        }
    }

    free(sa);
    free(rank);
    free(nextRank);
    free(temp);
    free(cnt);
    free(pos);
    free(lcp);
    return answer;
}
```

```JavaScript
var smallestUniqueSubarray = function(nums) {
    const n = nums.length;

    let sa = new Int32Array(n);
    let rank = Int32Array.from(nums);
    let nextRank = new Int32Array(n);

    for (let i = 0; i < n; ++i) {
        sa[i] = i;
    }

    // 倍增构造排序后的后缀数组
    let maxRank = 0;
    for (const num of nums) {
        maxRank = Math.max(maxRank, num);
    }

    let temp = new Int32Array(n);
    const cnt = new Int32Array(Math.max(n + 1, maxRank + 2));

    const countingSort = (getKey) => {
        cnt.fill(0, 0, maxRank + 2);

        for (const i of sa) {
            ++cnt[getKey(i)];
        }

        for (let i = 1; i <= maxRank + 1; ++i) {
            cnt[i] += cnt[i - 1];
        }

        for (let p = n - 1; p >= 0; --p) {
            const i = sa[p];
            temp[--cnt[getKey(i)]] = i;
        }

        [sa, temp] = [temp, sa];
    };

    for (let k = 1; k < n; k *= 2) {
        // 先按第二关键字排序，再按第一关键字稳定排序
        countingSort(i => i + k < n ? rank[i + k] + 1 : 0);
        countingSort(i => rank[i] + 1);

        nextRank[sa[0]] = 0;

        // 给排序后的新后缀分配排名
        for (let i = 1; i < n; ++i) {
            const x = sa[i - 1], y = sa[i];
            const rx = x + k < n ? rank[x + k] : -1;
            const ry = y + k < n ? rank[y + k] : -1;

            nextRank[y] = nextRank[x] + (rank[x] !== rank[y] || rx !== ry ? 1 : 0);
        }

        [rank, nextRank] = [nextRank, rank];
        maxRank = rank[sa[n - 1]];

        // n 个后缀有 n 个排名，排名各不相同，说明排序完毕
        if (maxRank === n - 1) {
            break;
        }
    }

    // Kasai 算法构造 LCP
    const pos = new Int32Array(n);
    const lcp = new Int32Array(n);
    for (let i = 0; i < n; ++i) {
        pos[sa[i]] = i;
    }

    let h = 0;
    for (let i = 0; i < n; ++i) {
        if (pos[i] === 0) {
            h = 0;
            continue;
        }

        const j = sa[pos[i] - 1];
        while (i + h < n && j + h < n && nums[i + h] === nums[j + h]) {
            ++h;
        }

        lcp[pos[i]] = h;

        if (h > 0) {
            --h;
        }
    }

    let answer = n;
    for (let i = 0; i < n; ++i) {
        const next = i + 1 < n ? lcp[i + 1] : 0;

        const need = Math.max(lcp[i], next) + 1;
        if (sa[i] + need <= n) {
            answer = Math.min(answer, need);
        }
    }

    return answer;
};
```

```TypeScript
function smallestUniqueSubarray(nums: number[]): number {
    const n = nums.length;

    let sa = new Int32Array(n);
    let rank = Int32Array.from(nums);
    let nextRank = new Int32Array(n);

    for (let i = 0; i < n; ++i) {
        sa[i] = i;
    }

    // 倍增构造排序后的后缀数组
    let maxRank = 0;
    for (const num of nums) {
        maxRank = Math.max(maxRank, num);
    }

    let temp = new Int32Array(n);
    const cnt = new Int32Array(Math.max(n + 1, maxRank + 2));

    const countingSort = (getKey: (i: number) => number): void => {
        cnt.fill(0, 0, maxRank + 2);

        for (const i of sa) {
            ++cnt[getKey(i)];
        }

        for (let i = 1; i <= maxRank + 1; ++i) {
            cnt[i] += cnt[i - 1];
        }

        for (let p = n - 1; p >= 0; --p) {
            const i = sa[p];
            temp[--cnt[getKey(i)]] = i;
        }

        [sa, temp] = [temp, sa];
    };

    for (let k = 1; k < n; k *= 2) {
        // 先按第二关键字排序，再按第一关键字稳定排序
        countingSort(i => i + k < n ? rank[i + k] + 1 : 0);
        countingSort(i => rank[i] + 1);

        nextRank[sa[0]] = 0;

        // 给排序后的新后缀分配排名
        for (let i = 1; i < n; ++i) {
            const x = sa[i - 1], y = sa[i];
            const rx = x + k < n ? rank[x + k] : -1;
            const ry = y + k < n ? rank[y + k] : -1;

            nextRank[y] = nextRank[x] + (rank[x] !== rank[y] || rx !== ry ? 1 : 0);
        }

        [rank, nextRank] = [nextRank, rank];
        maxRank = rank[sa[n - 1]];

        // n 个后缀有 n 个排名，排名各不相同，说明排序完毕
        if (maxRank === n - 1) {
            break;
        }
    }

    // Kasai 算法构造 LCP
    const pos = new Int32Array(n);
    const lcp = new Int32Array(n);
    for (let i = 0; i < n; ++i) {
        pos[sa[i]] = i;
    }

    let h = 0;
    for (let i = 0; i < n; ++i) {
        if (pos[i] === 0) {
            h = 0;
            continue;
        }

        const j = sa[pos[i] - 1];
        while (i + h < n && j + h < n && nums[i + h] === nums[j + h]) {
            ++h;
        }

        lcp[pos[i]] = h;

        if (h > 0) {
            --h;
        }
    }

    let answer = n;
    for (let i = 0; i < n; ++i) {
        const next = i + 1 < n ? lcp[i + 1] : 0;

        const need = Math.max(lcp[i], next) + 1;
        if (sa[i] + need <= n) {
            answer = Math.min(answer, need);
        }
    }

    return answer;
}
```

```Rust
impl Solution {
    pub fn smallest_unique_subarray(nums: Vec<i32>) -> i32 {
        let n = nums.len();

        let mut sa: Vec<usize> = (0..n).collect();
        let mut rank: Vec<usize> = nums.iter().map(|&x| x as usize).collect();
        let mut next_rank = vec![0_usize; n];

        // 倍增构造排序后的后缀数组
        let mut max_rank = rank.iter().copied().max().unwrap();
        let mut temp = vec![0_usize; n];
        let mut cnt = vec![0_usize; (n + 1).max(max_rank + 2)];

        fn counting_sort<F: Fn(usize) -> usize>(
            sa: &mut Vec<usize>,
            temp: &mut Vec<usize>,
            cnt: &mut [usize],
            max_rank: usize,
            get_key: F,
        ) {
            cnt[..max_rank + 2].fill(0);

            for &i in sa.iter() {
                cnt[get_key(i)] += 1;
            }

            for i in 1..=max_rank + 1 {
                cnt[i] += cnt[i - 1];
            }

            for p in (0..sa.len()).rev() {
                let i = sa[p];
                let key = get_key(i);
                cnt[key] -= 1;
                temp[cnt[key]] = i;
            }

            std::mem::swap(sa, temp);
        }

        let mut k = 1;
        while k < n {
            // 先按第二关键字排序，再按第一关键字稳定排序
            counting_sort(&mut sa, &mut temp, &mut cnt, max_rank, |i| {
                if i + k < n { rank[i + k] + 1 } else { 0 }
            });
            counting_sort(&mut sa, &mut temp, &mut cnt, max_rank, |i| {
                rank[i] + 1
            });

            next_rank[sa[0]] = 0;

            // 给排序后的新后缀分配排名
            for i in 1..n {
                let (x, y) = (sa[i - 1], sa[i]);
                let rx = if x + k < n { rank[x + k] + 1 } else { 0 };
                let ry = if y + k < n { rank[y + k] + 1 } else { 0 };

                next_rank[y] = next_rank[x] + usize::from(rank[x] != rank[y] || rx != ry);
            }

            std::mem::swap(&mut rank, &mut next_rank);
            max_rank = rank[sa[n - 1]];

            // n 个后缀有 n 个排名，排名各不相同，说明排序完毕
            if max_rank == n - 1 {
                break;
            }

            k <<= 1;
        }

        // Kasai 算法构造 LCP
        let mut pos = vec![0_usize; n];
        let mut lcp = vec![0_usize; n];
        for (i, &index) in sa.iter().enumerate() {
            pos[index] = i;
        }

        let mut h = 0;
        for i in 0..n {
            if pos[i] == 0 {
                h = 0;
                continue;
            }

            let j = sa[pos[i] - 1];
            while i + h < n && j + h < n && nums[i + h] == nums[j + h] {
                h += 1;
            }

            lcp[pos[i]] = h;

            if h > 0 {
                h -= 1;
            }
        }

        let mut answer = n;
        for i in 0..n {
            let next = if i + 1 < n { lcp[i + 1] } else { 0 };

            let need = lcp[i].max(next) + 1;
            if sa[i] + need <= n {
                answer = answer.min(need);
            }
        }

        answer as i32
    }
}
```

**复杂度分析**

- 时间复杂度：$O(n\log n)$，其中 $n$ 是 $nums$ 的长度，由于题目给定 $nums$ 中的元素大小与 $n$ 同量级，因此计数排序的复杂度计算也使用 $n$。倍增算法配合计数排序优化求解后缀数组 $sa$ 需要 $O(n\log n)$，Kasai 算法求解最长公共前缀数组均摊后为 $O(n)$。综上，总时间复杂度为 $O(n\log n)$。
- 空间复杂度：$O(n)$。后缀数组 sa、rank 和其他辅助数组均需要 $O(n)$。设 $U=max(nums)$，计数排序数组需要 $O(n+U)$，在本题中可以近似为 $O(n)$。

#### 扩展方法

本题还可以使用 $SAM$，即「[后缀自动机](https://leetcode.cn/link/?target=https%3A%2F%2Foi-wiki.org%2Fstring%2Fsam%2F)」算法求解，同样属于超纲的内容，其涉及的概念广度和算法深度较大，感兴趣的读者可以自行学习相关算法后尝试。
