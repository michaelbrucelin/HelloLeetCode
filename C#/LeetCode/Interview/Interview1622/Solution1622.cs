using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Interview.Interview1622
{
    public class Solution1622 : Interface1622
    {
        /// <summary>
        /// 状态机
        /// </summary>
        /// <param name="K"></param>
        /// <returns></returns>
        public IList<string> PrintKMoves(int K)
        {
            Dictionary<(char, char), (int, int, char)> _map = new Dictionary<(char, char), (int, int, char)>()
            {
                {('_','R'),(1,0,'D')},{('_','D'),(0,-1,'L')},{('_','L'),(-1,0,'U')},{('_','U'),(0,1,'R')},
                {('X','R'),(-1,0,'U')},{('X','U'),(0,-1,'L')},{('X','L'),(1,0,'D')},{('X','D'),(0,1,'R')}
            };
            FrozenDictionary<(char, char), (int, int, char)> map = _map.ToFrozenDictionary();

            List<List<char>> buffer = [['_']];
            int pr = 0, pc = 0, _pr, _pc, __pr, __pc; char pd = 'R', _pd;
            while (K-- > 0)
            {
                (__pr, __pc, _pd) = map[(buffer[pr][pc], pd)];
                (_pr, _pc) = (pr + __pr, pc + __pc);
                if (_pr == -1)
                {
                    buffer.Insert(0, []);
                    for (int i = buffer[1].Count; i > 0; i--) buffer[0].Add('_');
                    _pr = 0; pr++;
                }
                else if (_pr == buffer.Count)
                {
                    buffer.Add([]);
                    for (int i = buffer[0].Count; i > 0; i--) buffer[_pr].Add('_');
                }
                if (_pc == -1)
                {
                    for (int i = buffer.Count - 1; i >= 0; i--) buffer[i].Insert(0, '_');
                    _pc = 0; pc++;
                }
                else if (_pc == buffer[_pr].Count)
                {
                    for (int i = buffer.Count - 1; i >= 0; i--) buffer[i].Add('_');
                }
                buffer[pr][pc] = buffer[pr][pc] == '_' ? 'X' : '_';

                (pr, pc, pd) = (_pr, _pc, _pd);
            }
            buffer[pr][pc] = pd;

            int cnt = buffer.Count;
            string[] result = new string[cnt];
            for (int i = 0; i < cnt; i++) result[i] = new string([.. buffer[i]]);
            return result;
        }
    }
}
