using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2408
{
    public class Solution2408
    {
    }

    /// <summary>
    /// 模拟
    /// </summary>
    public class SQL : Interface2408
    {
        public SQL(IList<string> names, IList<int> columns)
        {
            db = new Dictionary<string, Dictionary<int, IList<string>>>();
            ids = new Dictionary<string, int>();
            ccnts = new Dictionary<string, int>();
            for (int i = 0, cnt = names.Count; i < cnt; i++)
            {
                db.Add(names[i], new Dictionary<int, IList<string>>());
                ccnts.Add(names[i], columns[i]);
                ids.Add(names[i], 1);
            }
        }

        private Dictionary<string, Dictionary<int, IList<string>>> db;
        private Dictionary<string, int> ccnts;
        private Dictionary<string, int> ids;

        public bool Ins(string name, IList<string> row)
        {
            if (db.TryGetValue(name, out var table) && row.Count == ccnts[name])
            {
                table.Add(ids[name]++, row);
                return true;
            }
            return false;
        }

        public void Rmv(string name, int rowId)
        {
            if (db.TryGetValue(name, out var table)) table.Remove(rowId);
        }

        public string Sel(string name, int rowId, int columnId)
        {
            if (db.TryGetValue(name, out var table) && --columnId < ccnts[name] && table.TryGetValue(rowId, out var row)) return row[columnId];
            return "<null>";
        }

        public IList<string> Exp(string name)
        {
            if (db.TryGetValue(name, out var table))
            {
                List<string> csv = [];
                StringBuilder buffer = new StringBuilder();
                foreach (int id in table.Keys)
                {
                    buffer.Append(id);
                    foreach (string col in table[id])
                    {
                        buffer.Append(',');
                        buffer.Append(col);
                    }
                    csv.Add(buffer.ToString());
                    buffer.Clear();
                }
                return csv;
            }
            return [];
        }
    }
}
