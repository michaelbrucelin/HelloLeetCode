using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCP.LCP0052
{
    public class Solution0052 : Interface0052
    {
        /// <summary>
        /// 倒序遍历合并区间
        /// 题本身不难，易错
        /// </summary>
        /// <param name="root"></param>
        /// <param name="ops"></param>
        /// <returns></returns>
        public int GetNumber(TreeNode root, int[][] ops)
        {
            List<int> tree = [];
            dfs(root, tree);
            int result = 0, cnt = tree.Count;
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 0; i < cnt; i++) map.Add(tree[i], i);
            List<(int, int)> list = [], _list = [];
            int t, l, r, _l, _r, point; bool flag;
            for (int i = ops.Length - 1; i >= 0; i--)
            {
                cnt = list.Count; t = ops[i][0]; _l = l = map[ops[i][1]]; _r = r = map[ops[i][2]];
                point = r - l + 1;
                flag = true;
                _list.Clear();
                for (int j = 0; j < cnt; j++)
                {
                    if (list[j].Item2 < l)
                    {
                        _list.Add(list[j]);
                    }
                    else if (list[j].Item1 > r)
                    {
                        if (flag) { _list.Add((_l, _r)); flag = false; }
                        _list.Add(list[j]);
                    }
                    else if (list[j].Item1 <= l && list[j].Item2 >= r)
                    {
                        _list.Add(list[j]); point = 0; flag = false;
                    }
                    else if (list[j].Item1 >= l && list[j].Item2 <= r)
                    {
                        point -= list[j].Item2 - list[j].Item1 + 1;
                    }
                    else if (list[j].Item1 <= l)
                    {
                        _l = list[j].Item1; point -= list[j].Item2 - l + 1;
                    }
                    else if (list[j].Item2 >= r)
                    {
                        _r = list[j].Item2; point -= r - list[j].Item1 + 1;
                    }
                }
                if (flag) _list.Add((_l, _r));
                result += t * point;
                list.Clear();
                list.AddRange(_list);
            }

            return result;

            static void dfs(TreeNode node, List<int> list)
            {
                if (node == null) return;
                dfs(node.left, list);
                list.Add(node.val);
                dfs(node.right, list);
            }
        }
    }
}
