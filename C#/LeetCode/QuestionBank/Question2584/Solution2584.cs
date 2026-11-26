using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question2584
{
    public class Solution2584 : Interface2584
    {
        /// <summary>
        /// 暴力查找
        /// 先将每个元素分解质因数
        /// 用n个集合记录所有后缀数组的质因数情况
        /// 从左到右遍历，使用一个集合维护前缀数组的质因数情况
        /// 然后比较两个集合即可
        /// 
        /// 逻辑没问题，TLE，参考测试用例03
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        public int FindValidSplit(int[] nums)
        {
            int max = nums[0], len = nums.Length;
            for (int i = 0; i < len; i++) max = Math.Max(max, nums[i]);
            List<int> primes = GetPrimes(max + 1);
            HashSet<int>[] sets = new HashSet<int>[len];
            HashSet<int>[] suffixs = new HashSet<int>[len + 1];
            suffixs[^1] = [];
            int cnt = primes.Count;
            for (int i = len - 1, num, prime; i >= 0; i--)
            {
                sets[i] = [];
                suffixs[i] = [.. suffixs[i + 1]];
                num = nums[i];
                for (int j = 0; j < cnt && num != 1; j++)
                {
                    prime = primes[j];
                    while (num % prime == 0) { sets[i].Add(prime); suffixs[i].Add(prime); num /= prime; }
                }
            }

            HashSet<int> prefix = [];
            for (int i = 0; i < len - 1; i++)
            {
                prefix.UnionWith(sets[i]);
                if (HasIntersection(prefix, suffixs[i + 1])) return i;
            }

            return -1;

            static bool HasIntersection(HashSet<int> a, HashSet<int> b)
            {
                if (a.Count == 0 || b.Count == 0) return true;
                return a.Count <= b.Count ? !b.Overlaps(a) : !a.Overlaps(b);
            }

            static List<int> GetPrimes(int n)
            {
                List<int> primes = [];
                bool[] mask = new bool[n]; Array.Fill(mask, true);
                for (int i = 2; i < n; i++)
                {
                    if (mask[i]) primes.Add(i);
                    for (int j = 0; j < primes.Count && i * primes[j] < n; j++)
                    {
                        mask[i * primes[j]] = false;
                        if (i % primes[j] == 0) break;
                    }
                }

                return primes;
            }
        }
    }
}
