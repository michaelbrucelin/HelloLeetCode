using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview0410
{
    public class Solution0410 : Interface0410
    {
        /// <summary>
        /// DFS暴力查找
        /// 
        /// 看题目的数据量，大概率会TLE，先写出来试试
        /// ... 提交不但通过了，还击败100%
        /// </summary>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <returns></returns>
        public bool CheckSubTree(TreeNode t1, TreeNode t2)
        {
            if (t2 == null) return true;
            if (t1 == null) return false;

            return check(t1, t2) || CheckSubTree(t1.left, t2) || CheckSubTree(t1.right, t2);

            static bool check(TreeNode t1, TreeNode t2)
            {
                if (t1 == null && t2 == null) return true;
                if (t1 == null || t2 == null) return false;
                return t1.val == t2.val && check(t1.left, t2.left) && check(t1.right, t2.right);
            }
        }
    }
}
