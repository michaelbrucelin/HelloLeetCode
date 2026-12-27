### [交通信号灯的颜色](https://leetcode.cn/problems/traffic-signal-color/solutions/4067044/jiao-tong-xin-hao-deng-de-yan-se-by-leet-og5i/)

#### 方法一：模拟

**思路与算法**

根据题意直接对剩余时间 $timer$ 进行条件判断即可：

- 若 $timer=0$，返回 `"Green"`；
- 若 $timer=30$，返回 `"Orange"`；
- 若 $30<timer\le 90$，返回 `"Red"`；
- 其余情况均不满足上述条件，返回 `"Invalid"`。

**代码**

```C++
class Solution {
public:
    string trafficSignal(int timer) {
        if (timer == 0) {
            return "Green";
        }
        if (timer == 30) {
            return "Orange";
        }
        if (timer > 30 && timer <= 90) {
            return "Red";
        }
        return "Invalid";
    }
};
```

```Java
class Solution {
    public String trafficSignal(int timer) {
        if (timer == 0) {
            return "Green";
        }
        if (timer == 30) {
            return "Orange";
        }
        if (timer > 30 && timer <= 90) {
            return "Red";
        }
        return "Invalid";
    }
}
```

```Python
class Solution:
    def trafficSignal(self, timer: int) -> str:
        if timer == 0:
            return "Green"
        if timer == 30:
            return "Orange"
        if 30 < timer <= 90:
            return "Red"
        return "Invalid"
```

```JavaScript
var trafficSignal = function(timer) {
    if (timer === 0) {
        return "Green";
    }
    if (timer === 30) {
        return "Orange";
    }
    if (timer > 30 && timer <= 90) {
        return "Red";
    }
    return "Invalid";
};
```

```TypeScript
function trafficSignal(timer: number): string {
    if (timer === 0) {
        return "Green";
    }
    if (timer === 30) {
        return "Orange";
    }
    if (timer > 30 && timer <= 90) {
        return "Red";
    }
    return "Invalid";
};
```

```Go
func trafficSignal(timer int) string {
    if timer == 0 {
        return "Green"
    }
    if timer == 30 {
        return "Orange"
    }
    if timer > 30 && timer <= 90 {
        return "Red"
    }
    return "Invalid"
}
```

```CSharp
public class Solution {
    public string TrafficSignal(int timer) {
        if (timer == 0) {
            return "Green";
        }
        if (timer == 30) {
            return "Orange";
        }
        if (timer > 30 && timer <= 90) {
            return "Red";
        }
        return "Invalid";
    }
}
```

```C
char* trafficSignal(int timer) {
    if (timer == 0) {
        return "Green";
    }
    if (timer == 30) {
        return "Orange";
    }
    if (timer > 30 && timer <= 90) {
        return "Red";
    }
    return "Invalid";
}
```

```Rust
impl Solution {
    pub fn traffic_signal(timer: i32) -> String {
        if timer == 0 {
            return "Green".to_string();
        }
        if timer == 30 {
            return "Orange".to_string();
        }
        if timer > 30 && timer <= 90 {
            return "Red".to_string();
        }
        "Invalid".to_string()
    }
}
```

**复杂度分析**

- 时间复杂度：$O(1)$。
- 空间复杂度：$O(1)$。
