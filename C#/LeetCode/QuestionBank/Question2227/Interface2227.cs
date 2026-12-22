using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2227
{
    /// <summary>
    /// Your Encrypter object will be instantiated and called as such:
    /// Encrypter obj = new Encrypter(keys, values, dictionary);
    /// string param_1 = obj.Encrypt(word1);
    /// int param_2 = obj.Decrypt(word2);
    /// </summary>
    public interface Interface2227
    {
        // public Encrypter(char[] keys, string[] values, string[] dictionary){ }

        public string Encrypt(string word1);

        public int Decrypt(string word2);
    }
}
