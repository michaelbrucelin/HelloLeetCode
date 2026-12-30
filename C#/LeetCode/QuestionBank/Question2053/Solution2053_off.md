### [数组中第 K 个独一无二的字符串](https://leetcode.cn/problems/kth-distinct-string-in-an-array/solutions/1077086/zha-zhu-zhi-jian-de-pan-zi-by-leetcode-s-r92u/)

#### 方法一：哈希表

**思路与算法**

我们可以用哈希表来统计数组 $arr$ 中每种字符串的频数。

统计完成后，我们顺序遍历数组，如果遍历到的字符串在数组中出现频数为 $1$，则我们将计数 $k$ 减去 $1$。当上述操作后 $k$ 到达 $0$ 时，对应的字符串即为第 $k$ 个独一无二的字符串，我们返回该字符串作为答案。若遍历完成数组，$k$ 仍未到达 $0$，则该数组中不存在第 $k$ 个独一无二的字符串，此时我们返回空字符串。

**代码**

```C++
class Solution {
public:
    string kthDistinct(vector<string>& arr, int k) {
        // 维护 arr 中每个字符串的频数
        unordered_map<string, int> freq;
        for (const string& s: arr){
            if (!freq.count(s)){
                freq[s] = 0;
            }
            ++freq[s];
        }
        // 遍历 arr 寻找第 k 个独一无二的字符串
        for (const string& s: arr){
            if (freq[s] == 1){
                --k;
                if (k == 0){
                    return s;
                }
            }
        }
        return "";
    }
};
```

```Python
class Solution:
    def kthDistinct(self, arr: List[str], k: int) -> str:
        # 维护 arr 中每个字符串的频数
        freq = Counter(arr)
        # 遍历 arr 寻找第 k 个独一无二的字符串
        for s in arr:
            if freq[s] == 1:
                k -= 1
                if k == 0:
                    return s
        return ""
```

```Java
class Solution {
    public String kthDistinct(String[] arr, int k) {
        // 维护 arr 中每个字符串的频数
        Map<String, Integer> freq = new HashMap<>();
        for (String s : arr) {
            freq.put(s, freq.getOrDefault(s, 0) + 1);
        }
        // 遍历 arr 寻找第 k 个独一无二的字符串
        for (String s : arr) {
            if (freq.get(s) == 1) {
                --k;
                if (k == 0) {
                    return s;
                }
            }
        }
        return "";
    }
}
```

```CSharp
public class Solution {
    public string KthDistinct(string[] arr, int k) {
        // 维护 arr 中每个字符串的频数
        Dictionary<string, int> freq = new Dictionary<string, int>();
        foreach (string s in arr) {
            if (!freq.ContainsKey(s)) {
                freq[s] = 0;
            }
            freq[s]++;
        }
        // 遍历 arr 寻找第 k 个独一无二的字符串
        foreach (string s in arr) {
            if (freq[s] == 1) {
                --k;
                if (k == 0) {
                    return s;
                }
            }
        }
        return "";
    }
}
```

```Go
func kthDistinct(arr []string, k int) string {
    // 维护 arr 中每个字符串的频数
    freq := make(map[string]int)
    for _, s := range arr {
        freq[s]++
    }
    // 遍历 arr 寻找第 k 个独一无二的字符串
    for _, s := range arr {
        if freq[s] == 1 {
            k--
            if k == 0 {
                return s
            }
        }
    }
    return ""
}
```

```C
typedef struct {
    char* key;
    int val;
    UT_hash_handle hh;
} HashItem;

char * kthDistinct(char ** arr, int arrSize, int k) {
    // 维护 arr 中每个字符串的频数
    HashItem* freq = NULL;
    for (int i = 0; i < arrSize; i++) {
        HashItem* entry = NULL;
        HASH_FIND_STR(freq, arr[i], entry);
        if (entry == NULL) {
            entry = (HashItem*)malloc(sizeof(HashItem));
            entry->key = arr[i];
            entry->val = 0;
            HASH_ADD_STR(freq, key, entry);
        }
        entry->val++;
    }

    // 遍历 arr 寻找第 k 个独一无二的字符串
    for (int i = 0; i < arrSize; i++) {
        HashItem* entry = NULL;
        HASH_FIND_STR(freq, arr[i], entry);
        if (entry != NULL && entry->val == 1) {
            k--;
            if (k == 0) {
                // 清理哈希表
                HashItem *curr = NULL, *tmp = NULL;
                HASH_ITER(hh, freq, curr, tmp) {
                    HASH_DEL(freq, curr);
                    free(curr);
                }
                return arr[i];
            }
        }
    }

    // 清理哈希表
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, freq, curr, tmp) {
        HASH_DEL(freq, curr);
        free(curr);
    }

    return "";
}
```

```JavaScript
var kthDistinct = function(arr, k) {
    // 维护 arr 中每个字符串的频数
    const freq = new Map();
    for (const s of arr) {
        freq.set(s, (freq.get(s) || 0) + 1);
    }
    // 遍历 arr 寻找第 k 个独一无二的字符串
    for (const s of arr) {
        if (freq.get(s) === 1) {
            --k;
            if (k === 0) {
                return s;
            }
        }
    }
    return "";
};
```

```TypeScript
function kthDistinct(arr: string[], k: number): string {
    // 维护 arr 中每个字符串的频数
    const freq = new Map<string, number>();
    for (const s of arr) {
        freq.set(s, (freq.get(s) || 0) + 1);
    }
    // 遍历 arr 寻找第 k 个独一无二的字符串
    for (const s of arr) {
        if (freq.get(s) === 1) {
            --k;
            if (k === 0) {
                return s;
            }
        }
    }
    return "";
}
```

```Rust
use std::collections::HashMap;

impl Solution {
    pub fn kth_distinct(arr: Vec<String>, k: i32) -> String {
        // 维护 arr 中每个字符串的频数
        let mut freq: HashMap<&String, i32> = HashMap::new();
        for s in &arr {
            *freq.entry(s).or_insert(0) += 1;
        }
        // 遍历 arr 寻找第 k 个独一无二的字符串
        let mut k = k;
        for s in &arr {
            if freq[s] == 1 {
                k -= 1;
                if k == 0 {
                    return s.clone();
                }
            }
        }
        String::new()
    }
}
```

**复杂度分析**

- 时间复杂度：$O(\sum_in_i)$，即数组 $arr$ 中字符串长度总和，其中 $n_i$ 为字符串 $arr[i]$ 的长度。即为维护频数哈希表和寻找第 $k$ 个独一无二的字符串的时间复杂度。
- 空间复杂度：$O(\sum_in_i)$，即为哈希集合的空间开销。
