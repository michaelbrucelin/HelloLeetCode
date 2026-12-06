### [2097\. 合法重新排列数对](https://leetcode.cn/problems/valid-arrangement-of-pairs/)

难度：困难

给你一个下标从 **0** 开始的二维整数数组 `pairs`，其中 <code>pairs[i] = [start<sub>i</sub>, end<sub>i</sub>]</code>。如果 `pairs` 的一个重新排列，满足对每一个下标 `i` （ `1 <= i < pairs.length` ）都有 <code>end<sub>i-1</sub> == start<sub>i</sub></code>，那么我们就认为这个重新排列是 `pairs` 的一个 **合法重新排列**。

请你返回 **任意一个** `pairs` 的合法重新排列。

**注意：** 数据保证至少存在一个 `pairs` 的合法重新排列。

**示例 1：**

> **输入：** pairs = \[[5,1],[4,5],[11,9],[9,4]]
> **输出：** \[[11,9],[9,4],[4,5],[5,1]]
> **解释：**
> 输出的是一个合法重新排列，因为每一个 end<sub>i-1</sub> 都等于 start<sub>i</sub>。
> <code>end<sub>0</sub> = 9 == 9 = start<sub>1</sub></code>
> <code>end<sub>1</sub> = 4 == 4 = start<sub>2</sub></code>
> <code>end<sub>2</sub> = 5 == 5 = start<sub>3</sub></code>

**示例 2：**

> **输入：** pairs = \[[1,3],[3,2],[2,1]]
> **输出：** \[[1,3],[3,2],[2,1]]
> **解释：**
> 输出的是一个合法重新排列，因为每一个 end<sub>i-1</sub> 都等于 start<sub>i</sub>。
> <code>end<sub>0</sub> = 3 == 3 = start<sub>1</sub></code>
> <code>end<sub>1</sub> = 2 == 2 = start<sub>2</sub></code>
> 重新排列后的数组 \[[2,1],[1,3],[3,2]] 和 \[[3,2],[2,1],[1,3]] 都是合法的。

**示例 3：**

> **输入：** pairs = \[[1,2],[1,3],[2,1]]
> **输出：** \[[1,2],[2,1],[1,3]]
> **解释：**
> 输出的是一个合法重新排列，因为每一个 end<sub>i-1</sub> 都等于 start<sub>i</sub>。
> <code>end<sub>0</sub> = 2 == 2 = start<sub>1</sub></code>
> <code>end<sub>1</sub> = 1 == 1 = start<sub>2</sub></code>

**提示：**

- <code>1 <= pairs.length <= 10<sup>5</sup></code>
- `pairs[i].length == 2`
- <code>0 <= start<sub>i</sub>, end<sub>i</sub> <= 10<sup>9</sup></code>
- <code>start<sub>i</sub> != end<sub>i</sub></code>
- `pairs` 中不存在一模一样的数对。
- 至少 **存在** 一个合法的 `pairs` 重新排列。
