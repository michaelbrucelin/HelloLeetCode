using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2408
{
    /// <summary>
    /// Your SQL object will be instantiated and called as such:
    /// SQL obj = new SQL(names, columns);
    /// bool param_1 = obj.Ins(name,row);
    /// obj.Rmv(name,rowId);
    /// string param_3 = obj.Sel(name,rowId,columnId);
    /// IList<string> param_4 = obj.Exp(name);
    /// </summary>
    public interface Interface2408
    {
        // public SQL(IList<string> names, IList<int> columns){ }

        public bool Ins(string name, IList<string> row);

        public void Rmv(string name, int rowId);

        public string Sel(string name, int rowId, int columnId);

        public IList<string> Exp(string name);
    }
}
