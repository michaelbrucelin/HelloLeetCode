### [震惊！14天周期吐血推导，用时击败99%用户](https://leetcode.cn/problems/prison-cells-after-n-days/solutions/1665301/by-fenciely-lkup/?envType=problem-list-v2&envId=04xjKEs9)

#### 前言

很多题解通过跑程序找到了14这个周期，或者直接使用14这个数字但是没解释其来源，楼主通过公式推导获得了此规律，想分享给更多疑惑的人

#### 解题思路

**1、状态转移**

设第$i$天第$j$个房间的状态为$D[i][j]$，则状态转移公式为：
`D[i][j] = D[i-1][j-1] ^ D[i-1][j+1] ^ 1（if 0<j<6）`
`D[i][j] = 0 （if j==0 or j==7）`
（异或运算：`0^1=1, 1^0=1, 0^0=0, 1^1=0`，异或运算符合交换律和结合律，本题中相邻两个房间状态相同时，置当前房间状态为1，可以理解为相邻房间状态异或，然后再与1异或）
即`0^a=a, a^0=a`

**2、寻找周期**

由题意可知，从第一天到第$N$天，第$1$个房间和第$8$个房间永远为闲置状态（状态为$0$）
设$8$个房间的第$1$天的状态为：`s1, s2, s3, s4, s5, s6, s7, s8`
那么接下来第$1 \sim N$天，最左边的`s_1`和最后边的`s_8`永远是$0$
第1天状态为：`0, s2, s3, s4, s5, s6, s7, 0`
第2天第2个房间的状态为：`0^s3^1 = s3^1`
第3天第3个房间的状态为：`s3^1^s3^s5^1^1 = (s3^s3)^1^s5^(1^1) = 0^1^s5^0 = s5^1`
![](./assets/img/Solution0957_oth.webp)

由推导可知，每14天为1个循环周期

#### 代码

```go
class Solution:
    def prisonAfterNDays(self, cells: List[int], n: int) -> List[int]:
        n = n % 14
        if not n:
            n = 14
        new_status = [0] * len(cells)
        for day in range(n):
            for i in range(1, len(cells) - 1):
                new_status[i] = cells[i-1] ^ cells[i+1] ^ 1
            cells = copy.deepcopy(new_status)
        return new_status
```
