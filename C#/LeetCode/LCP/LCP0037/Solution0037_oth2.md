### [图解二分算法](https://leetcode.cn/problems/zui-xiao-ju-xing-mian-ji/solutions/713372/tu-jie-er-fen-suan-fa-by-lucifer1004-q0i4/?envType=problem-list-v2&envId=04xjKEs9)

#### 解题思路

![](./assets/img/Solution0037_oth2.webp)

容易看出，我们只需要找到最上方的交点、最下方的交点、最左边的交点以及最右边的交点，就可以确定最后的矩形。那么，原问题就变为求出这四个交点的位置。

我们以上图为例来进行分析。

首先考虑找最右边的交点。

显然，当$x\rightarrow \infty$ 时，直线的顺序从下到上满足斜率递增，同斜率的情况下满足截距递增。当我们逐渐向左移动时，这样的规律一直会保持到最右边的交点，也即点R处。之后，无论我们怎么向左移动，都不会恢复到这一顺序。

也即，我们利用直线之间的上下顺序，将整个空间分成了左右两部分。右半边的顺序与$x\rightarrow \infty$ 的顺序一致；而左半边的顺序与$x\rightarrow \infty$ 不一致。从而，我们就可以对x进行二分查找，确定点R的横坐标。

最左边的交点可以以类似的方法求出。

下面考虑最上面的交点。

当$y\rightarrow \infty$ 时，直线的顺序从左到右满足斜率递减，同斜率的情况下截距递减。当我们逐渐向下移动时，这样的规律一直保持到最上方的交点，也即点$R$处。因此，我们可以对$y$进行二分查找，确定点$R$的纵坐标。

最下方的交点可以以类似的方法求出。

注意在二分检验的时候，我们并不需要对所有的值进行排序，而只需要按照极限情况下的顺序依次计算，判断是否有不满足顺序关系的相邻元素对即可。

总时间复杂度为$O(N\log N+NT)$。这里T是二分查找的最大次数。

#### 代码

```cpp
const int T = 50;
const double inf = 1e9;

class Solution {
public:
    double minRecSize(vector<vector<int>>& lines) {
        int n = lines.size();
        if (n == 1)
            return 0.0;

        double rl = -inf, rr = inf;
        int t = T;
        sort(lines.begin(), lines.end(), [](vector<int> &a, vector<int> &b){
            return a[0] < b[0] || (a[0] == b[0] && a[1] < b[1]);
        });
        while (t--) {
            double mid = (rl + rr) * 0.5;
            bool conflict = false;
            for (int i = 0; i < n - 1; ++i) {
                double a = (double)lines[i][0] * mid + lines[i][1];
                double b = (double)lines[i + 1][0] * mid + lines[i + 1][1];
                if (a - b > 1e-8) {
                    conflict = true;
                    break;
                }
            }
            if (conflict)
                rl = mid;
            else
                rr = mid;
        }

        t = T;
        double ll = -inf, lr = inf;
        sort(lines.begin(), lines.end(), [](vector<int> &a, vector<int> &b){
            return a[0] > b[0] || (a[0] == b[0] && a[1] < b[1]);
        });
        while (t--) {
            double mid = (ll + lr) * 0.5;
            bool conflict = false;
            for (int i = 0; i < n - 1; ++i) {
                double a = (double)lines[i][0] * mid + lines[i][1];
                double b = (double)lines[i + 1][0] * mid + lines[i + 1][1];
                if (a - b > 1e-8) {
                    conflict = true;
                    break;
                }
            }
            if (conflict)
                lr = mid;
            else
                ll = mid;
        }

        t = T;
        double ul = -inf, ur = inf;
        sort(lines.begin(), lines.end(), [](vector<int> &a, vector<int> &b){
            return a[0] > b[0] || (a[0] == b[0] && a[1] > b[1]);
        });
        while (t--) {
            double mid = (ul + ur) * 0.5;
            bool conflict = false;
            for (int i = 0; i < n - 1; ++i) {
                double a = (mid - lines[i][1]) / lines[i][0];
                double b = (mid - lines[i + 1][1]) / lines[i + 1][0];
                if (a - b > 1e-8) {
                    conflict = true;
                    break;
                }
            }
            if (conflict)
                ul = mid;
            else
                ur = mid;
        }

        t = T;
        double dl = -inf, dr = inf;
        sort(lines.begin(), lines.end(), [](vector<int> &a, vector<int> &b){
            return a[0] < b[0] || (a[0] == b[0] && a[1] > b[1]);
        });
        while (t--) {
            double mid = (dl + dr) * 0.5;
            bool conflict = false;
            for (int i = 0; i < n - 1; ++i) {
                double a = (mid - lines[i][1]) / lines[i][0];
                double b = (mid - lines[i + 1][1]) / lines[i + 1][0];
                if (a - b > 1e-8) {
                    conflict = true;
                    break;
                }
            }
            if (conflict)
                dr = mid;
            else
                dl = mid;
        }

        if (ll - rr > 1e-8)
            return 0.0;

        return (rr - ll) * (ur - dl);
    }
};
```
