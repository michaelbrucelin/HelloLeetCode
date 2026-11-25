### [240\. 搜索二维矩阵 II](https://leetcode.cn/problems/search-a-2d-matrix-ii/)

难度：中等

编写一个高效的算法来搜索 <code>m &times; n</code> 矩阵 `matrix` 中的一个目标值 `target`。该矩阵具有以下特性：

- 每行的元素从左到右升序排列。
- 每列的元素从上到下升序排列。

**示例 1：**

> ![](./assets/img/Question0240_01.jpg)
> **输入：** matrix = \[[1,4,7,11,15],[2,5,8,12,19],[3,6,9,16,22],[10,13,14,17,24],[18,21,23,26,30]], target = 5
> **输出：** true

**示例 2：**

> ![](./assets/img/Question0240_02.jpg)
> **输入：** matrix = \[[1,4,7,11,15],[2,5,8,12,19],[3,6,9,16,22],[10,13,14,17,24],[18,21,23,26,30]], target = 20
> **输出：** false

**提示：**

- `m == matrix.length`
- `n == matrix[i].length`
- `1 <= n, m <= 300`
- <code>-10<sup>9</sup> <= matrix[i][j] <= 10<sup>9</sup></code>
- 每行的所有元素从左到右升序排列
- 每列的所有元素从上到下升序排列
- <code>-10<sup>9</sup> <= target <= 10<sup>9</sup></code>
