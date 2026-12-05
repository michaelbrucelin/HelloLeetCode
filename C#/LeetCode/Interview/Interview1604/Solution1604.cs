using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1604
{
    public class Solution1604 : Interface1604
    {
        /// <summary>
        /// 分类讨论，枚举
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        public string Tictactoe(string[] board)
        {
            int N = board.Length;

            for (int r = 0; r < N; r++)
            {
                if (board[r][0] == ' ') continue;
                for (int c = 1; c < N; c++) if (board[r][c] != board[r][0]) goto CONTINUE;
                return $"{board[r][0]}";
            CONTINUE:;
            }
            for (int c = 0; c < N; c++)
            {
                if (board[0][c] == ' ') continue;
                for (int r = 1; r < N; r++) if (board[r][c] != board[0][c]) goto CONTINUE;
                return $"{board[0][c]}";
            CONTINUE:;
            }
            if (board[0][0] != ' ')
            {
                for (int i = 1; i < N; i++) if (board[i][i] != board[0][0]) goto CONTINUE;
                return $"{board[0][0]}";
            CONTINUE:;
            }
            if (board[0][N - 1] != ' ')
            {
                for (int i = 1; i < N; i++) if (board[i][N - 1 - i] != board[0][N - 1]) goto CONTINUE;
                return $"{board[0][N - 1]}";
            CONTINUE:;
            }
            for (int r = 0; r < N; r++) for (int c = 0; c < N; c++) if (board[r][c] == ' ') return "Pending";

            return "Draw";
        }
    }
}
