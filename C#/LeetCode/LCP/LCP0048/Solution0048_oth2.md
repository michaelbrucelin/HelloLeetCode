### [朴素java写法 比较好理解](https://leetcode.cn/problems/fsa7oZ/solutions/1017731/po-su-javaxie-fa-bi-jiao-hao-li-jie-by-s-j4rd/)

#### 解题思路

首先就是一些函数
howManyWins(黑) = 整个棋盘上下一个子，黑子有多少种赢法。
howManyWins(白) = 整个棋盘上下一个子，白子有多少种赢法。
check(x,y) = 在(x,y)上落了一个黑子之后，黑子现在有多少种一步胜利的情况。
threeInFive -> (Set) = 找出在连续的5个格子内，有3个黑子，2个空格，没有白子的情况，范围那两个空格的位置。

if howManyWins(黑) > 0 return 黑
if howManyWins(白）> 2: return 白
if howManyWins(白）== 1:
check(x,y) > 1 return 黑
check(x,y) <= 1 return 平局
for position in threeInFive():
check(x,y) > 1 return 黑
return 平局

1 第一步黑子先下，如果黑子一个子能赢，那么黑赢。
2 考虑要下白子的情况，如果下一个白子有大于一种情况可以赢，那么下一个黑子堵不住，所以白赢。如果下一个白子能赢的情况就1种，那么在那个地方下黑子，查看下一个黑子能赢的情况有几种，有1种那么白子能堵平局，>1白子不能堵，黑赢。
3 考虑3in5的情况，寻找类似 xBBBx xxBBB BxxBB 情况中的x，连续5个格子没有白子有3个黑子2个空格，那么对于每一个这样子的位置，先下一个黑，然后看这个黑下完之后，就变成了情况2中，只剩下两个子可以下的情况，检查下一个黑子能赢有几种，大于1白子堵不了黑赢，小于等于1就是平局。

有个优化，当下完某一个子之后重新检查胜负情况的时候，不需要检查整个棋盘，因为下的那个子必然是胜利5子中的一个，所以只要遍历这个子为中心，10\*10的空间就行了。

#### 代码

```java
class Solution {
    public String gobang(int[][] pieces) {
        Map<Integer, Map<Integer, Integer>> map = new HashMap<>();
        for (int[] piece : pieces) {
            map.putIfAbsent(piece[0], new HashMap<>());
            map.get(piece[0]).put(piece[1], piece[2]);
        }

        if (howManyWins(map, 0).size() > 0) return "Black";
        Set<String> whiteWins = howManyWins(map, 1);
        if (whiteWins.size() > 0) {
            if (whiteWins.size() > 1) return "White";
            int[] onlyPosition = new int[2];
            for (String s : whiteWins) {
                onlyPosition[0] = Integer.parseInt(s.split(";")[0]);
                onlyPosition[1] = Integer.parseInt(s.split(";")[1]);
            }
            if (check(map, onlyPosition[0], onlyPosition[1]).size() > 1) return "Black";
            else return "None";
        }

        Set<String> emptyPositions = threeInFive(map);

        for (String p : emptyPositions) {
            int p0 = Integer.parseInt(p.split(";")[0]);
            int p1 = Integer.parseInt(p.split(";")[1]);
            if (check(map, p0, p1).size() > 1) return "Black";
        }
        return "None";
    }

    public Set<String> threeInFive(Map<Integer, Map<Integer, Integer>> map) {
        Set<String> set = new HashSet<>();
        for (Integer x : map.keySet()) {
            for (Integer y : map.get(x).keySet()) {
                if (map.get(x).get(y) == 0) {

                    for (int[] dir : dirs) {
                        List<Integer> left = new ArrayList<>();
                        int step = 1;
                        while (step <= 4) {
                            int nx = x + dir[0] * step;
                            int ny = y + dir[1] * step;
                            if (!map.containsKey(nx)) {
                                if (left.size() > 1) break;
                                left.add(step);
                            } else if (!map.get(nx).containsKey(ny)) {
                                if (left.size() > 1) break;
                                left.add(step);
                            } else if (map.get(nx).get(ny) != 0) break;
                            step++;
                        }
                        if (step != 5) continue;
                        for (int l : left) {
                            set.add((x + dir[0] * l) + ";" + (y + dir[1] * l));
                        }
                    }
                }
            }
        }
        return set;
    }

    int[][] dirs =
            new int[][]{{1, 0}, {-1, 0}, {0, 1}, {0, -1}, {1, 1}, {1, -1}, {-1, 1}, {-1, -1}};

    public Set<String> check(Map<Integer, Map<Integer, Integer>> map, int x, int y) {
        Set<String> set = new HashSet<>();
        for (int[] dir : dirs) {
            for (int i = 0; i < 5; ++i) {
                int j = 0;
                int left = -10;
                for (j = 0; j < 5; ++j) {
                    if (i == j) continue;
                    int xPos = x + dir[0] * (i - j);
                    int yPos = y + dir[1] * (i - j);
                    if (!map.containsKey(xPos)) {
                        if (left != -10) break;
                        left = i - j;
                    } else if (!map.get(xPos).containsKey(yPos)) {
                        if (left != -10) break;
                        left = i - j;
                    } else if (map.get(xPos).get(yPos) != 0) break;
                }
                if (j != 5) continue;
                if (left != -10) {
                    String s = (x + dir[0] * left) + ";" + (y + dir[1] * left);
                    set.add(s);
                }
            }
        }
        return set;
    }

    public Set<String> howManyWins(Map<Integer, Map<Integer, Integer>> map, int color) {
        Set<String> set = new HashSet<>();
        for (Integer x : map.keySet()) {
            for (Integer y : map.get(x).keySet()) {
                if (map.get(x).get(y) == color) {
                    for (int[] dir : dirs) {
                        int step = 1;
                        int left = 0;
                        while (step <= 4) {
                            int nx = x + dir[0] * step;
                            int ny = y + dir[1] * step;
                            if (!map.containsKey(nx)) {
                                if (left != 0) break;
                                left = step;
                            } else if (!map.get(nx).containsKey(ny)) {
                                if (left != 0) break;
                                left = step;
                            } else if (map.get(nx).get(ny) != color) break;
                            step++;
                        }
                        if (step != 5) continue;
                        String s = (x + dir[0] * left) + ";" + (y + dir[1] * left);
                        set.add(s);
                    }
                }
            }
        }
        return set;
    }
}
```
