### [每隔 n 个顾客打折](https://leetcode.cn/problems/apply-discount-every-n-orders/solutions/108076/mei-ge-n-ge-gu-ke-da-zhe-by-leetcode-solution/)

#### 方法一：模拟

我们将所有的物品以及它们的价格存放进哈希映射（$HashMap$）中。对于哈希映射中的每个键值对，键表示物品的编号，值表示物品的价格，这样我们就可以方便快速地统计每一位顾客的消费金额了。

为了判断每一位顾客是否可以得到折扣，我们还需要使用一个计数器表示当前顾客的序号，如果该序号是 `n` 的倍数，我们就按照 `discount` 对顾客的消费金额进行打折。

```C++
class Cashier {
private:
    unordered_map<int, int> price;
    int n, discount;
    int custom_id;

public:
    Cashier(int _n, int _d, vector<int>& products, vector<int>& prices): n(_n), discount(_d), custom_id(0) {
        for (int i = 0; i < products.size(); ++i) {
            price[products[i]] = prices[i];
        }
    }

    double getBill(vector<int> product, vector<int> amount) {
        ++custom_id;
        double payment = 0;
        for (int i = 0; i < product.size(); ++i) {
            payment += price[product[i]] * amount[i];
        }
        if (custom_id % n == 0) {
            payment -= payment * discount / 100;
        }
        return payment;
    }
};
```

```Python
class Cashier:
    def __init__(self, n: int, discount: int, products: List[int], prices: List[int]):
        self.price = dict()
        for product, price in zip(products, prices):
            self.price[product] = price
        self.n = n
        self.discount = discount
        self.custom_id = 0

    def getBill(self, product: List[int], amount: List[int]) -> float:
        self.custom_id += 1
        payment = 0.0
        for k, v in zip(product, amount):
            payment += self.price[k] * v
        if self.custom_id % self.n == 0:
            payment -= payment * self.discount / 100
        return payment
```

```Java
class Cashier {
    private Map<Integer, Integer> price;
    private int n;
    private int discount;
    private int customId;

    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n = n;
        this.discount = discount;
        this.customId = 0;
        this.price = new HashMap<>();

        for (int i = 0; i < products.length; i++) {
            price.put(products[i], prices[i]);
        }
    }

    public double getBill(int[] product, int[] amount) {
        customId++;
        double payment = 0.0;

        for (int i = 0; i < product.length; i++) {
            payment += price.get(product[i]) * amount[i];
        }

        if (customId % n == 0) {
            payment -= payment * discount / 100.0;
        }

        return payment;
    }
}
```

```CSharp
public class Cashier {
    private Dictionary<int, int> price;
    private int n;
    private int discount;
    private int customId;

    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n = n;
        this.discount = discount;
        this.customId = 0;
        this.price = new Dictionary<int, int>();

        for (int i = 0; i < products.Length; i++) {
            price[products[i]] = prices[i];
        }
    }

    public double GetBill(int[] product, int[] amount) {
        customId++;
        double payment = 0.0;

        for (int i = 0; i < product.Length; i++) {
            payment += price[product[i]] * amount[i];
        }

        if (customId % n == 0) {
            payment -= payment * discount / 100.0;
        }

        return payment;
    }
}
```

```Go
type Cashier struct {
    price    map[int]int
    n        int
    discount int
    customId int
}

func Constructor(n int, discount int, products []int, prices []int) Cashier {
    priceMap := make(map[int]int)
    for i := 0; i < len(products); i++ {
        priceMap[products[i]] = prices[i]
    }

    return Cashier{
        price:    priceMap,
        n:        n,
        discount: discount,
        customId: 0,
    }
}

func (this *Cashier) GetBill(product []int, amount []int) float64 {
    this.customId++
    payment := 0.0

    for i := 0; i < len(product); i++ {
        payment += float64(this.price[product[i]] * amount[i])
    }

    if this.customId % this.n == 0 {
        payment -= payment * float64(this.discount) / 100.0
    }

    return payment
}
```

```Python
class Cashier:
    def __init__(self, n: int, discount: int, products: List[int], prices: List[int]):
        self.n = n
        self.discount = discount
        self.custom_id = 0
        self.price = {}

        for i in range(len(products)):
            self.price[products[i]] = prices[i]

    def getBill(self, product: List[int], amount: List[int]) -> float:
        self.custom_id += 1
        payment = 0.0

        for i in range(len(product)):
            payment += self.price[product[i]] * amount[i]

        if self.custom_id % self.n == 0:
            payment -= payment * self.discount / 100.0

        return payment
```

```C
typedef struct {
    int key;
    int val;
    UT_hash_handle hh;
} HashItem;

HashItem* hashFindItem(HashItem **obj, int key) {
    HashItem *pEntry = NULL;
    HASH_FIND_INT(*obj, &key, pEntry);
    return pEntry;
}

bool hashAddItem(HashItem **obj, int key, int val) {
    if (hashFindItem(obj, key)) {
        return false;
    }
    HashItem *pEntry = (HashItem *)malloc(sizeof(HashItem));
    pEntry->key = key;
    pEntry->val = val;
    HASH_ADD_INT(*obj, key, pEntry);
    return true;
}

bool hashSetItem(HashItem **obj, int key, int val) {
    HashItem *pEntry = hashFindItem(obj, key);
    if (!pEntry) {
        return hashAddItem(obj, key, val);
    } else {
        pEntry->val = val;
        return true;
    }
}

int hashGetItem(HashItem **obj, int key, int defaultVal) {
    HashItem *pEntry = hashFindItem(obj, key);
    if (!pEntry) {
        return defaultVal;
    }
    return pEntry->val;
}

void hashFree(HashItem **obj) {
    HashItem *curr = NULL, *tmp = NULL;
    HASH_ITER(hh, *obj, curr, tmp) {
        HASH_DEL(*obj, curr);
        free(curr);
    }
}

typedef struct {
    HashItem *price;
    int n;
    int discount;
    int customId;
} Cashier;

Cashier* cashierCreate(int n, int discount, int* products, int productsSize, int* prices, int pricesSize) {
    Cashier* obj = (Cashier*)malloc(sizeof(Cashier));
    obj->n = n;
    obj->discount = discount;
    obj->customId = 0;
    obj->price = NULL;

    for (int i = 0; i < productsSize && i < pricesSize; i++) {
        hashAddItem(&obj->price, products[i], prices[i]);
    }

    return obj;
}

double cashierGetBill(Cashier* obj, int* product, int productSize, int* amount, int amountSize) {
    obj->customId++;
    double payment = 0.0;

    for (int i = 0; i < productSize && i < amountSize; i++) {
        int price = hashGetItem(&obj->price, product[i], 0);
        payment += price * amount[i];
    }

    if (obj->customId % obj->n == 0) {
        payment -= payment * obj->discount / 100.0;
    }

    return payment;
}

void cashierFree(Cashier* obj) {
    hashFree(&obj->price);
    free(obj);
}

```

```JavaScript
var Cashier = function(n, discount, products, prices) {
    this.n = n;
    this.discount = discount;
    this.customId = 0;
    this.price = {};

    for (let i = 0; i < products.length; i++) {
        this.price[products[i]] = prices[i];
    }
};

Cashier.prototype.getBill = function(product, amount) {
    this.customId++;
    let payment = 0.0;

    for (let i = 0; i < product.length; i++) {
        payment += this.price[product[i]] * amount[i];
    }

    if (this.customId % this.n === 0) {
        payment -= payment * this.discount / 100.0;
    }

    return payment;
};
```

```TypeScript
class Cashier {
    private price: Map<number, number>;
    private n: number;
    private discount: number;
    private customId: number;

    constructor(n: number, discount: number, products: number[], prices: number[]) {
        this.n = n;
        this.discount = discount;
        this.customId = 0;
        this.price = new Map<number, number>();

        for (let i = 0; i < products.length; i++) {
            this.price.set(products[i], prices[i]);
        }
    }

    getBill(product: number[], amount: number[]): number {
        this.customId++;
        let payment = 0.0;

        for (let i = 0; i < product.length; i++) {
            payment += this.price.get(product[i])! * amount[i];
        }

        if (this.customId % this.n === 0) {
            payment -= payment * this.discount / 100.0;
        }

        return payment;
    }
}
```

```Rust
use std::collections::HashMap;

struct Cashier {
    price: HashMap<i32, i32>,
    n: i32,
    discount: i32,
    custom_id: i32,
}

impl Cashier {
    fn new(n: i32, discount: i32, products: Vec<i32>, prices: Vec<i32>) -> Self {
        let mut price_map = HashMap::new();
        for i in 0..products.len() {
            price_map.insert(products[i], prices[i]);
        }

        Cashier {
            price: price_map,
            n,
            discount,
            custom_id: 0,
        }
    }

    fn get_bill(&mut self, product: Vec<i32>, amount: Vec<i32>) -> f64 {
        self.custom_id += 1;
        let mut payment = 0.0;

        for i in 0..product.len() {
            let price = self.price.get(&product[i]).unwrap_or(&0);
            payment += (*price as f64) * (amount[i] as f64);
        }

        if self.custom_id % self.n == 0 {
            payment -= payment * (self.discount as f64) / 100.0;
        }

        payment
    }
}
```

**复杂度分析**

- 时间复杂度：预处理（$Cashier$ 类的构造函数）的时间复杂度为 $O(P)$，其中 $P$ 是数组 `products` 和 `prices` 的长度。`getBill()` 的时间复杂度为 $O(M)$，其中 $M$ 是数组 `product` 和 `amount` 的长度。
- 空间复杂度：预处理的空间复杂度为 $O(P)$。`getBill()` 的额外（预处理的结果之外）空间复杂度为 $O(1)$。
