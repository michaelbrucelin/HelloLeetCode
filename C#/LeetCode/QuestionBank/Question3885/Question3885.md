### [3885\. 设计事件管理器](https://leetcode.cn/problems/design-event-manager/)

难度：中等

给你一组初始事件列表，其中每个事件有一个唯一的 `eventId` 和一个 `priority`（优先级）。

实现 `EventManager` 类：

- `EventManager(int[][] events)` 使用给定事件初始化管理器，其中 <code>events[i] = [eventId<sub>i</sub>, priority<sub>i</sub>]</code>。
- `void updatePriority(int eventId, int newPriority)` 更新具有 id 为 `eventId` 的 **活跃** 事件的优先级为 `newPriority`。
- `int pollHighest()` 移除并返回具有 **最高优先级** 的 **活跃事件** 的 `eventId`。如果有多个活动事件具有相同的优先级，则返回 `eventId` 最小的事件。如果没有活跃事件，则返回 -1。

如果一个事件没有被 `pollHighest()` 移除，则称其为 **活跃事件**。

**示例 1：**

> **输入：**
> ["EventManager", "pollHighest", "updatePriority", "pollHighest", "pollHighest"]
> \[[\[[5, 7], [2, 7], [9, 4]]], [], [9, 7], [], []]
> **输出：**
> [null, 2, null, 5, 9]
> **解释**
>
> ```c
> EventManager eventManager = new EventManager(\[[5,7], [2,7], [9,4]]);  // 使用三个事件初始化管理器
> eventManager.pollHighest();                                            // 两个事件 5 和 2 的优先级均为 7，因此返回 id 最小的事件 2
> eventManager.updatePriority(9, 7);                                     // 将事件 9 的优先级更新为 7
> eventManager.pollHighest();                                            // 剩下的优先级最高的事件是 5 和 9，返回 5
> eventManager.pollHighest();                                            // 返回 9
> ```

**示例 2：**

> **输入：**
> ["EventManager", "pollHighest", "pollHighest", "pollHighest"]
> \[[\[[4, 1], [7, 2]]], [], [], []]
> **输出：**
> [null, 7, 4, -1]
> **解释**
>
> ```c
> EventManager eventManager = new EventManager(\[[4,1], [7,2]]);  // 使用两个事件初始化管理器
> eventManager.pollHighest();                                     // 返回 7
> eventManager.pollHighest();                                     // 返回 4
> eventManager.pollHighest();                                     // 没有剩余事件，返回 -1
> ```

**提示：**

- <code>1 <= events.length <= 10<sup>5</sup></code>
- `events[i] = [eventId, priority]`
- <code>1 <= eventId <= 10<sup>9</sup></code>
- <code>1 <= priority <= 10<sup>9</sup></code>
- `events` 中的所有 `eventId` 值都是 **唯一的**。
- <code>1 <= newPriority <= 10<sup>9</sup></code>
- 对每次调用 `updatePriority`，`eventId` 都指向一个 **活跃事件**。
- 对 `updatePriority` 和 `pollHighest` 的总调用次数最多为 <code>10<sup>5</sup></code> 次。
