### [最后 K 个数的乘积](https://leetcode.cn/problems/product-of-the-last-k-numbers/solutions/101222/zui-hou-k-ge-shu-de-cheng-ji-by-leetcode-solution/)

#### 方法一：

如果没有 $0$ 的话，直接考虑维护一个前缀积 $prefixProduct[i]$ 表示前 $i$ 个数的乘积即可，答案就是 $\frac{prefixProduct[n]}{prefixProduct[n-k]}$，其中 $n$ 表示当前 $prefixProduct$ 数组的长度。那么如何处理 $0$ 呢？可以注意到如果出现 $0$ 的话，那么 $0$ 之前的数对答案都是没有用的了，所以我们可以遇到 $0$ 的时候直接清空 $prefixProduct$ 数组，那么询问的时候我们要求的是末尾 $k$ 个数的乘积，如果这时候我们 $prefixProduct$ 数组的长度小于 $k$，说明末尾 $k$ 个数里肯定有 $0$，直接输出 $0$ 即可，否则输出 $\frac{prefixProduct[n]}{prefixProduct[n-k]}$，简言之：

$$getProduct(k)=\begin{cases}0, & n<k \\ \frac{prefixProduct[n]}{prefixProduct[n-k]}, & n\ge k\end{cases}$$

，其中 $n=prefixProduct.length()$。

```C++
class ProductOfNumbers {
private:
    vector<int> prefixProduct;

public:
    ProductOfNumbers() {
        prefixProduct.push_back(1);
    }

    void add(int num) {
        if (num == 0) {
            prefixProduct.clear();
            prefixProduct.push_back(1);
        } else {
            prefixProduct.push_back(num * prefixProduct.back());
        }
    }

    int getProduct(int k) {
        int n = prefixProduct.size();
        if (n <= k) {
            return 0;
        }
        return prefixProduct[n - 1] / prefixProduct[n - 1 - k];
    }
};
```

```Java
class ProductOfNumbers {
    private List<Integer> prefixProduct;

    public ProductOfNumbers() {
        prefixProduct = new ArrayList<>();
        prefixProduct.add(1);
    }

    public void add(int num) {
        if (num == 0) {
            prefixProduct.clear();
            prefixProduct.add(1);
        } else {
            prefixProduct.add(num * prefixProduct.get(prefixProduct.size() - 1));
        }
    }

    public int getProduct(int k) {
        int n = prefixProduct.size();
        if (n <= k) {
            return 0;
        }
        return prefixProduct.get(n - 1) / prefixProduct.get(n - 1 - k);
    }
}
```

```CSharp
public class ProductOfNumbers {
    private List<int> prefixProduct;

    public ProductOfNumbers() {
        prefixProduct = new List<int>();
        prefixProduct.Add(1);
    }

    public void Add(int num) {
        if (num == 0) {
            prefixProduct.Clear();
            prefixProduct.Add(1);
        } else {
            prefixProduct.Add(num * prefixProduct[prefixProduct.Count - 1]);
        }
    }

    public int GetProduct(int k) {
        int n = prefixProduct.Count;
        if (n <= k) {
            return 0;
        }
        return prefixProduct[n - 1] / prefixProduct[n - 1 - k];
    }
}
```

```Go
type ProductOfNumbers struct {
    prefixProduct []int
}

func Constructor() ProductOfNumbers {
    return ProductOfNumbers{
        prefixProduct: []int{1},
    }
}

func (this *ProductOfNumbers) Add(num int) {
    if num == 0 {
        this.prefixProduct = []int{1}
    } else {
        last := this.prefixProduct[len(this.prefixProduct)-1]
        this.prefixProduct = append(this.prefixProduct, num*last)
    }
}

func (this *ProductOfNumbers) GetProduct(k int) int {
    n := len(this.prefixProduct)
    if n <= k {
        return 0
    }
    return this.prefixProduct[n-1] / this.prefixProduct[n-1-k]
}
```

```Python
class ProductOfNumbers:
    def __init__(self):
        self.prefix_product = [1]

    def add(self, num: int) -> None:
        if num == 0:
            self.prefix_product = [1]
        else:
            self.prefix_product.append(num * self.prefix_product[-1])

    def getProduct(self, k: int) -> int:
        n = len(self.prefix_product)
        if n <= k:
            return 0
        return self.prefix_product[n - 1] // self.prefix_product[n - 1 - k]
```

```C
class ProductOfNumbers:
    def __init__(self):
        self.prefix_product = [1]

    def add(self, num: int) -> None:
        if num == 0:
            self.prefix_product = [1]
        else:
            self.prefix_product.append(num * self.prefix_product[-1])

    def getProduct(self, k: int) -> int:
        n = len(self.prefix_product)
        if n <= k:
            return 0
        return self.prefix_product[n - 1] // self.prefix_product[n - 1 - k]
```

```JavaScript
var ProductOfNumbers = function() {
    this.prefixProduct = [1];
};

ProductOfNumbers.prototype.add = function(num) {
    if (num === 0) {
        this.prefixProduct = [1];
    } else {
        const last = this.prefixProduct[this.prefixProduct.length - 1];
        this.prefixProduct.push(num * last);
    }
};

ProductOfNumbers.prototype.getProduct = function(k) {
    const n = this.prefixProduct.length;
    if (n <= k) {
        return 0;
    }
    return this.prefixProduct[n - 1] / this.prefixProduct[n - 1 - k];
};

```

```TypeScript
class ProductOfNumbers {
    private prefixProduct: number[];

    constructor() {
        this.prefixProduct = [1];
    }

    add(num: number): void {
        if (num === 0) {
            this.prefixProduct = [1];
        } else {
            const last = this.prefixProduct[this.prefixProduct.length - 1];
            this.prefixProduct.push(num * last);
        }
    }

    getProduct(k: number): number {
        const n = this.prefixProduct.length;
        if (n <= k) {
            return 0;
        }
        return this.prefixProduct[n - 1] / this.prefixProduct[n - 1 - k];
    }
}
```

```Rust
struct ProductOfNumbers {
    prefix_product: Vec<i32>,
}

impl ProductOfNumbers {
    fn new() -> Self {
        ProductOfNumbers {
            prefix_product: vec![1],
        }
    }

    fn add(&mut self, num: i32) {
        if num == 0 {
            self.prefix_product.clear();
            self.prefix_product.push(1);
        } else {
            let last = *self.prefix_product.last().unwrap();
            self.prefix_product.push(num * last);
        }
    }

    fn get_product(&self, k: i32) -> i32 {
        let n = self.prefix_product.len();
        let k = k as usize;
        if n <= k {
            return 0;
        }
        self.prefix_product[n - 1] / self.prefix_product[n - 1 - k]
    }
}
```

**复杂度分析**

- **时间复杂度：** $add$ 和 $getProduct$ 复杂度均为 $O(1)$。
- **空间复杂度：** $O(n)$，需要额外提供一个辅助数组。

#### 方法二：

注意到题目说了一句话：**题目数据保证：任何时候，任一连续数字序列的乘积都在 $32-bit$ 整数范围内，不会溢出**，这其实告诉了我们如果只乘大于 $1$ 的数话，数字序列长度最多不会超过 $32$，因为大于 $1$ 最小的数 $2$ 的连着 $32$ 个乘起来已经达到题目乘积的上界，所以我们只需要忽略 $0$ 和 $1$，在查询的时候暴力乘复杂度就能得到保证。

开三个数组：

- $nums[i]$：存加入的数字 $nums[i]$
- $zeroCount[i]$：前 $i$ 数里 $0$ 的个数和，即 $0$ 个数的前缀和
- $prevNonOne[i]$：[0..i-1] 最后一个非 $0$ 和非 $1$ 的位置

对于 $add$ 操作：主要是 $zeroCount$ 和 $prevNonOne$ 数组怎么更新，由于 $zeroCount$ 存的是 $0$ 个数的前缀和，所以可以得到

$$zeroCount[n]=zeroCount[n-1]+(num==0)$$

对于 $prevNonOne$ 数组，由定义也很容易得到转移式：

$$prevNonOne[n]=\begin{cases}prevNonOne[n-1], & nums[n-1]<=1 \\ n-1, & nums[n-1]>1\end{cases}$$

更新都是 $O(1)$ 的。

对于 $getProduct$ 操作：先通过 $zeroCount$ 数组差分得到末尾 $k$ 个数里 $0$ 的个数，如果大于 $0$ 直接返回 $0$ 即可，否则就根据 $prevNonOne[i]$ 从最后一个位置开始不断往前跳然后计算答案，直到跳过 $k$ 个数结束，根据前面的性质分析我们会知道这个过程最多跳 $32$ 次。

```C++
class ProductOfNumbers {
private:
    vector<int> nums;
    vector<int> zeroCount;
    vector<int> prevNonOne;
    int n;

public:
    ProductOfNumbers() {
        nums.clear();
        zeroCount.clear();
        prevNonOne.clear();
        n = 0;
    }

    void add(int num) {
        n++;
        nums.push_back(num);

        prevNonOne.push_back(-1);
        if (n > 1) {
            if (nums[n-2] != 1 && nums[n-2] != 0) {
                prevNonOne[n-1] = n-2;
            } else {
                prevNonOne[n-1] = prevNonOne[n-2];
            }
        }

        zeroCount.push_back(num == 0 ? 1 : 0);
        if (n > 1) {
            zeroCount[n-1] += zeroCount[n-2];
        }
    }

    int getProduct(int k) {
        int totalZeros = zeroCount[n-1];
        if (n - k >= 1) {
            totalZeros -= zeroCount[n-1-k];
        }
        if (totalZeros > 0) {
            return 0;
        }

        int ans = 1;
        for (int i = n - 1; i >= n - k; ) {
            ans *= nums[i];
            i = prevNonOne[i];
        }
        return ans;
    }
};
```

```Java
class ProductOfNumbers {
    private List<Integer> nums;
    private List<Integer> zeroCount;
    private List<Integer> prevNonOne;
    private int n;

    public ProductOfNumbers() {
        nums = new ArrayList<>();
        zeroCount = new ArrayList<>();
        prevNonOne = new ArrayList<>();
        n = 0;
    }

    public void add(int num) {
        n++;
        nums.add(num);

        prevNonOne.add(-1);
        if (n > 1) {
            if (nums.get(n-2) != 1 && nums.get(n-2) != 0) {
                prevNonOne.set(n-1, n-2);
            } else {
                prevNonOne.set(n-1, prevNonOne.get(n-2));
            }
        }

        zeroCount.add(num == 0 ? 1 : 0);
        if (n > 1) {
            zeroCount.set(n-1, zeroCount.get(n-1) + zeroCount.get(n-2));
        }
    }

    public int getProduct(int k) {
        int totalZeros = zeroCount.get(n-1);
        if (n - k >= 1) {
            totalZeros -= zeroCount.get(n-1-k);
        }
        if (totalZeros > 0) {
            return 0;
        }

        int ans = 1;
        for (int i = n - 1; i >= n - k; ) {
            ans *= nums.get(i);
            i = prevNonOne.get(i);
        }
        return ans;
    }
}
```

```CSharp
public class ProductOfNumbers {
    private List<int> nums;
    private List<int> zeroCount;
    private List<int> prevNonOne;
    private int n;

    public ProductOfNumbers() {
        nums = new List<int>();
        zeroCount = new List<int>();
        prevNonOne = new List<int>();
        n = 0;
    }

    public void Add(int num) {
        n++;
        nums.Add(num);

        prevNonOne.Add(-1);
        if (n > 1) {
            if (nums[n-2] != 1 && nums[n-2] != 0) {
                prevNonOne[n-1] = n-2;
            } else {
                prevNonOne[n-1] = prevNonOne[n-2];
            }
        }

        zeroCount.Add(num == 0 ? 1 : 0);
        if (n > 1) {
            zeroCount[n-1] += zeroCount[n-2];
        }
    }

    public int GetProduct(int k) {
        int totalZeros = zeroCount[n-1];
        if (n - k >= 1) {
            totalZeros -= zeroCount[n-1-k];
        }
        if (totalZeros > 0) {
            return 0;
        }

        int ans = 1;
        for (int i = n - 1; i >= n - k; ) {
            ans *= nums[i];
            i = prevNonOne[i];
        }
        return ans;
    }
}
```

```Go
type ProductOfNumbers struct {
    nums        []int
    zeroCount   []int
    prevNonOne  []int
    n           int
}

func Constructor() ProductOfNumbers {
    return ProductOfNumbers{
        nums:       []int{},
        zeroCount:  []int{},
        prevNonOne: []int{},
        n:          0,
    }
}

func (this *ProductOfNumbers) Add(num int) {
    this.n++
    this.nums = append(this.nums, num)

    this.prevNonOne = append(this.prevNonOne, -1)
    if this.n > 1 {
        if this.nums[this.n-2] != 1 && this.nums[this.n-2] != 0 {
            this.prevNonOne[this.n-1] = this.n - 2
        } else {
            this.prevNonOne[this.n-1] = this.prevNonOne[this.n-2]
        }
    }

    zeroVal := 0
    if num == 0 {
        zeroVal = 1
    }
    this.zeroCount = append(this.zeroCount, zeroVal)
    if this.n > 1 {
        this.zeroCount[this.n-1] += this.zeroCount[this.n-2]
    }
}

func (this *ProductOfNumbers) GetProduct(k int) int {
    totalZeros := this.zeroCount[this.n-1]
    if this.n - k >= 1 {
        totalZeros -= this.zeroCount[this.n-1-k]
    }
    if totalZeros > 0 {
        return 0
    }

    ans := 1
    for i := this.n - 1; i >= this.n - k; {
        ans *= this.nums[i]
        i = this.prevNonOne[i]
    }
    return ans
}
```

```Python
class ProductOfNumbers:
    def __init__(self):
        self.nums = []
        self.zero_count = []
        self.prev_non_one = []
        self.n = 0

    def add(self, num: int) -> None:
        self.n += 1
        self.nums.append(num)

        self.prev_non_one.append(-1)
        if self.n > 1:
            if self.nums[self.n-2] != 1 and self.nums[self.n-2] != 0:
                self.prev_non_one[self.n-1] = self.n - 2
            else:
                self.prev_non_one[self.n-1] = self.prev_non_one[self.n-2]

        self.zero_count.append(1 if num == 0 else 0)
        if self.n > 1:
            self.zero_count[self.n-1] += self.zero_count[self.n-2]

    def getProduct(self, k: int) -> int:
        total_zeros = self.zero_count[self.n-1]
        if self.n - k >= 1:
            total_zeros -= self.zero_count[self.n-1-k]
        if total_zeros > 0:
            return 0

        ans = 1
        i = self.n - 1
        while i >= self.n - k:
            ans *= self.nums[i]
            i = self.prev_non_one[i]
        return ans
```

```C
typedef struct {
    int* nums;
    int* zeroCount;
    int* prevNonOne;
    int n;
    int capacity;
} ProductOfNumbers;

ProductOfNumbers* productOfNumbersCreate() {
    ProductOfNumbers* obj = (ProductOfNumbers*)malloc(sizeof(ProductOfNumbers));
    obj->capacity = 10;
    obj->nums = (int*)malloc(obj->capacity * sizeof(int));
    obj->zeroCount = (int*)malloc(obj->capacity * sizeof(int));
    obj->prevNonOne = (int*)malloc(obj->capacity * sizeof(int));
    obj->n = 0;
    return obj;
}

void resize(ProductOfNumbers* obj) {
    obj->capacity *= 2;
    obj->nums = (int*)realloc(obj->nums, obj->capacity * sizeof(int));
    obj->zeroCount = (int*)realloc(obj->zeroCount, obj->capacity * sizeof(int));
    obj->prevNonOne = (int*)realloc(obj->prevNonOne, obj->capacity * sizeof(int));
}

void productOfNumbersAdd(ProductOfNumbers* obj, int num) {
    if (obj->n >= obj->capacity) {
        resize(obj);
    }

    obj->n++;
    obj->nums[obj->n-1] = num;

    obj->prevNonOne[obj->n-1] = -1;
    if (obj->n > 1) {
        if (obj->nums[obj->n-2] != 1 && obj->nums[obj->n-2] != 0) {
            obj->prevNonOne[obj->n-1] = obj->n - 2;
        } else {
            obj->prevNonOne[obj->n-1] = obj->prevNonOne[obj->n-2];
        }
    }

    obj->zeroCount[obj->n-1] = (num == 0) ? 1 : 0;
    if (obj->n > 1) {
        obj->zeroCount[obj->n-1] += obj->zeroCount[obj->n-2];
    }
}

int productOfNumbersGetProduct(ProductOfNumbers* obj, int k) {
    int totalZeros = obj->zeroCount[obj->n-1];
    if (obj->n - k >= 1) {
        totalZeros -= obj->zeroCount[obj->n-1-k];
    }
    if (totalZeros > 0) {
        return 0;
    }

    int ans = 1;
    for (int i = obj->n - 1; i >= obj->n - k; ) {
        ans *= obj->nums[i];
        i = obj->prevNonOne[i];
    }
    return ans;
}

void productOfNumbersFree(ProductOfNumbers* obj) {
    free(obj->nums);
    free(obj->zeroCount);
    free(obj->prevNonOne);
    free(obj);
}
```

```JavaScript
var ProductOfNumbers = function() {
    this.nums = [];
    this.zeroCount = [];
    this.prevNonOne = [];
    this.n = 0;
};

ProductOfNumbers.prototype.add = function(num) {
    this.n++;
    this.nums.push(num);

    this.prevNonOne.push(-1);
    if (this.n > 1) {
        if (this.nums[this.n-2] !== 1 && this.nums[this.n-2] !== 0) {
            this.prevNonOne[this.n-1] = this.n - 2;
        } else {
            this.prevNonOne[this.n-1] = this.prevNonOne[this.n-2];
        }
    }

    this.zeroCount.push(num === 0 ? 1 : 0);
    if (this.n > 1) {
        this.zeroCount[this.n-1] += this.zeroCount[this.n-2];
    }
};

ProductOfNumbers.prototype.getProduct = function(k) {
    let totalZeros = this.zeroCount[this.n-1];
    if (this.n - k >= 1) {
        totalZeros -= this.zeroCount[this.n-1-k];
    }
    if (totalZeros > 0) {
        return 0;
    }

    let ans = 1;
    for (let i = this.n - 1; i >= this.n - k; ) {
        ans *= this.nums[i];
        i = this.prevNonOne[i];
    }
    return ans;
};
```

```TypeScript
class ProductOfNumbers {
    private nums: number[];
    private zeroCount: number[];
    private prevNonOne: number[];
    private n: number;

    constructor() {
        this.nums = [];
        this.zeroCount = [];
        this.prevNonOne = [];
        this.n = 0;
    }

    add(num: number): void {
        this.n++;
        this.nums.push(num);

        this.prevNonOne.push(-1);
        if (this.n > 1) {
            if (this.nums[this.n-2] !== 1 && this.nums[this.n-2] !== 0) {
                this.prevNonOne[this.n-1] = this.n - 2;
            } else {
                this.prevNonOne[this.n-1] = this.prevNonOne[this.n-2];
            }
        }

        this.zeroCount.push(num === 0 ? 1 : 0);
        if (this.n > 1) {
            this.zeroCount[this.n-1] += this.zeroCount[this.n-2];
        }
    }

    getProduct(k: number): number {
        let totalZeros = this.zeroCount[this.n-1];
        if (this.n - k >= 1) {
            totalZeros -= this.zeroCount[this.n-1-k];
        }
        if (totalZeros > 0) {
            return 0;
        }

        let ans = 1;
        for (let i = this.n - 1; i >= this.n - k; ) {
            ans *= this.nums[i];
            i = this.prevNonOne[i];
        }
        return ans;
    }
}
```

```Rust
struct ProductOfNumbers {
    nums: Vec<i32>,
    zero_count: Vec<i32>,
    prev_non_one: Vec<i32>,
    n: usize,
}

impl ProductOfNumbers {
    fn new() -> Self {
        ProductOfNumbers {
            nums: Vec::new(),
            zero_count: Vec::new(),
            prev_non_one: Vec::new(),
            n: 0,
        }
    }

    fn add(&mut self, num: i32) {
        self.n += 1;
        self.nums.push(num);

        self.prev_non_one.push(-1);
        if self.n > 1 {
            if self.nums[self.n-2] != 1 && self.nums[self.n-2] != 0 {
                self.prev_non_one[self.n-1] = (self.n - 2) as i32;
            } else {
                self.prev_non_one[self.n-1] = self.prev_non_one[self.n-2];
            }
        }

        let zero_val = if num == 0 { 1 } else { 0 };
        self.zero_count.push(zero_val);
        if self.n > 1 {
            self.zero_count[self.n-1] += self.zero_count[self.n-2];
        }
    }

    fn get_product(&self, k: i32) -> i32 {
        let k = k as usize;

        let mut total_zeros = self.zero_count[self.n-1];
        if self.n >= k + 1 {
            total_zeros -= self.zero_count[self.n-1-k];
        }
        if total_zeros > 0 {
            return 0;
        }

        let mut ans = 1;
        let mut i = self.n - 1;
        let end = self.n - k;

        while i >= end {
            ans *= self.nums[i];
            let next_i = self.prev_non_one[i];
            if next_i == -1 {
                break;
            }
            i = next_i as usize;
        }

        ans
    }
}
```

**复杂度分析**

- **时间复杂度：**add 操作复杂度为 $O(1)$ 和 $getProduct$ 操作复杂度最坏情况为 $O(\log_2 S)$，S 为值域的上界。
- **空间复杂度**：$O(n)$，需要额外提供三个辅助数组。
