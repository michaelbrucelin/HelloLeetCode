using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0205
{
    public class Solution0205 : Interface0205
    {
        /// <summary>
        /// 模拟
        /// </summary>
        /// <param name="l1"></param>
        /// <param name="l2"></param>
        /// <returns></returns>
        public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode dummy = new ListNode(), p = dummy, p1 = l1, p2 = l2;
            int x, carry = 0;
            while (p1 != null && p2 != null)
            {
                x = p1.val + p2.val + carry;
                if (x >= 10) { x -= 10; carry = 1; } else carry = 0;
                p.next = new ListNode(x);
                p = p.next; p1 = p1.next; p2 = p2.next;
            }
            while (p1 != null)
            {
                x = p1.val + carry;
                if (x >= 10) { x -= 10; carry = 1; } else carry = 0;
                p.next = new ListNode(x);
                p = p.next; p1 = p1.next;
            }
            while (p2 != null)
            {
                x = p2.val + carry;
                if (x >= 10) { x -= 10; carry = 1; } else carry = 0;
                p.next = new ListNode(x);
                p = p.next; p2 = p2.next;
            }
            if (carry > 0) p.next = new ListNode(carry);

            return dummy.next;
        }
    }
}
