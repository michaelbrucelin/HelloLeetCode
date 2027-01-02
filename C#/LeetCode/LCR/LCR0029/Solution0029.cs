using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0029
{
    public class Solution0029 : Interface0029
    {
        /// <summary>
        /// 遍历
        /// </summary>
        /// <param name="head"></param>
        /// <param name="insertVal"></param>
        /// <returns></returns>
        public Node Insert(Node head, int insertVal)
        {
            Node node = new Node(insertVal);
            if (head == null) { node.next = node; return node; }
            if (head.next == head) { head.next = node; node.next = head; return node.next; }

            Node p1 = head, p2 = head.next;
            do
            {
                if (p1.val <= insertVal && p2.val >= insertVal) break;
                if (p1.val > p2.val && (p1.val <= insertVal || p2.val >= insertVal)) break;
                p1 = p1.next;
                p2 = p2.next;
            } while (p1 != head);
            p1.next = node;
            node.next = p2;

            return head;
        }
    }
}
