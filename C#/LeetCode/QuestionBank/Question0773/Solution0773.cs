using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question0773
{
    public class Solution0773 : Interface0773
    {
        /// <summary>
        /// BFS + 状态压缩
        /// 一共720种可能
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        public int SlidingPuzzle(int[][] board)
        {
            int target = 123450;
            int start = getstate(board);
            if (start == target) return 0;

            int step = 0, state;
            Queue<int> queue = new(); queue.Enqueue(start);
            HashSet<int> set = [];                           // 可以将状态压缩为0-719，这里就不这么做了
            int[] dirs = [-1, 0, 1, 0, -1];
            int[][] _board = [[0, 0, 0], [0, 0, 0]];
            List<int> states;
            while (queue.Count > 0)
            {
                step++;
                for (int i = queue.Count; i > 0; i--)
                {
                    if (!set.Add(state = queue.Dequeue())) continue;
                    states = nextstate(state, _board, dirs);
                    foreach (int x in states)
                    {
                        if (x == target) return step;
                        queue.Enqueue(x);
                    }
                }
            }

            return -1;

            static List<int> nextstate(int state, int[][] board, int[] dirs)
            {
                List<int> states = [];
                int id = 5;
                while (id >= 0) { board[id / 3][id % 3] = state % 10; state /= 10; id--; }
                for (id = 0; id < 6 && board[id / 3][id % 3] != 0; id++) ;
                int r = id / 3, c = id % 3;
                for (int i = 0, _r, _c; i < 4; i++)
                {
                    _r = r + dirs[i]; _c = c + dirs[i + 1];
                    if (_r < 0 || _r > 1 || _c < 0 || _c > 2) continue;
                    (board[r][c], board[_r][_c]) = (board[_r][_c], board[r][c]);
                    states.Add(getstate(board));
                    (board[r][c], board[_r][_c]) = (board[_r][_c], board[r][c]);
                }

                return states;
            }

            static int getstate(int[][] board)
            {
                int state = 0;
                for (int i = 0; i < 2; i++) for (int j = 0; j < 3; j++) state = state * 10 + board[i][j];
                return state;
            }
        }
    }
}
