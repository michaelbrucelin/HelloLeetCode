### [209\. 长度最小的子数组](https://leetcode.cn/problems/minimum-size-subarray-sum/)

难度：中等

给定一个含有 `n` 个正整数的数组和一个正整数 `target`。

找出该数组中满足其总和大于等于 `target` 的长度最小的 **子数组[^1]** <code>[nums<sub>l</sub>, nums<sub>l+1</sub>, ..., nums<sub>r-1</sub>, nums<sub>r</sub>]</code>，并返回其长度**。**如果不存在符合条件的子数组，返回 `0`。

**示例 1：**

> **输入：** target = 7, nums = [2,3,1,2,4,3]
> **输出：** 2
> **解释：** 子数组 `[4,3]` 是该条件下的长度最小的子数组。

**示例 2：**

> **输入：** target = 4, nums = [1,4,4]
> **输出：** 1

**示例 3：**

> **输入：** target = 11, nums = [1,1,1,1,1,1,1,1]
> **输出：** 0

**提示：**

- <code>1 <= target <= 10<sup>9</sup></code>
- <code>1 <= nums.length <= 10<sup>5</sup></code>
- <code>1 <= nums[i] <= 10<sup>4</sup></code>

**进阶：**

- 如果你已经实现 `O(n)` 时间复杂度的解法, 请尝试设计一个 `O(nlog(n))` 时间复杂度的解法。

[^1]: **子数组** 是数组中连续的 **非空** 元素序列。
